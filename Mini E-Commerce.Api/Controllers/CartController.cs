using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_E_Commerce.Api.Dtos;
using Mini_E_Commerce.Core.Entities;
using Mini_E_Commerce.Core.Repositories;
using Mini_E_Commerce.Core.Specifications;
using System.Security.Claims;

namespace Mini_E_Commerce.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly IGenericRepository<Cart> _cartRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<CartItem> _cartItemRepo;
        private readonly IMapper _mapper;

        public CartController(
            IGenericRepository<Cart> cartRepo,
            IGenericRepository<Product> productRepo,
            IGenericRepository<CartItem> cartItemRepo,
            IMapper mapper)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _cartItemRepo = cartItemRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Gets the current user's cart
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var spec = new CartWithItemsAndProductsSpec(userId);
            var cart = await _cartRepo.GetEntityWithSpecAsync(spec);

            if (cart == null)
                return Ok(new CartDto { UserId = userId });

            return Ok(_mapper.Map<CartDto>(cart));
        }

        /// <summary>
        /// Adds a product to the user's cart
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            if (quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not authenticated.");

            var spec = new CartWithItemsAndProductsSpec(userId);
            var cart = await _cartRepo.GetEntityWithSpecAsync(spec);

            // Create cart if not exists
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveChangesAsync();
            }

            // Check if product already in cart
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                _cartRepo.UpdateAsync(cart); // Mark cart as modified
            }
            else
            {
                var product = await _productRepo.GetByIdAsync(productId);
                if (product == null)
                    return NotFound("Product not found.");

                var newItem = new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    CartId = cart.Id
                };

                await _cartItemRepo.AddAsync(newItem);
            }

            await _cartRepo.SaveChangesAsync();

            // Map to DTO and add success message
            var updatedCart = await _cartRepo.GetEntityWithSpecAsync(new CartWithItemsAndProductsSpec(userId));
            var cartDto = _mapper.Map<CartDto>(updatedCart);
            cartDto.Message = "Product added successfully";

            return Ok(cartDto);
        }

        /// <summary>
        /// Updates the quantity of a cart item
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            if (quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            var cartItem = await _cartItemRepo.GetByIdAsync(cartItemId);
            if (cartItem == null)
                return NotFound("Cart item not found.");

            cartItem.Quantity = quantity;
            _cartItemRepo.UpdateAsync(cartItem);

            await _cartRepo.SaveChangesAsync();

            var cart = await _cartRepo.GetByIdAsync(cartItem.CartId);
            var spec = new CartWithItemsAndProductsSpec(cart.UserId);
            var updatedCart = await _cartRepo.GetEntityWithSpecAsync(spec);
            var cartDto = _mapper.Map<CartDto>(updatedCart);
            cartDto.Message = "Cart item quantity updated";

            return Ok(cartDto);
        }

        /// <summary>
        /// Removes an item from the cart
        /// </summary>
        [HttpDelete("remove/{cartItemId}")]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var cartItem = await _cartItemRepo.GetByIdAsync(cartItemId);
            if (cartItem == null)
                return NotFound("Cart item not found.");

            _cartItemRepo.DeleteAsync(cartItem);
            await _cartRepo.SaveChangesAsync();

            var cart = await _cartRepo.GetByIdAsync(cartItem.CartId);
            var spec = new CartWithItemsAndProductsSpec(cart?.UserId);
            var updatedCart = await _cartRepo.GetEntityWithSpecAsync(spec);
            var cartDto = _mapper.Map<CartDto>(updatedCart);
            cartDto.Message = "Product removed from cart";

            return Ok(cartDto);
        }

        /// <summary>
        /// Clears all items from the cart
        /// </summary>
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var spec = new CartWithItemsAndProductsSpec(userId);
            var cart = await _cartRepo.GetEntityWithSpecAsync(spec);

            if (cart == null)
                return NotFound("Cart not found.");

            cart.Items.Clear();
            _cartRepo.UpdateAsync(cart);
            await _cartRepo.SaveChangesAsync();

            var cartDto = _mapper.Map<CartDto>(cart);
            cartDto.Message = "Cart cleared successfully";
            cartDto.Items = new List<CartItemDto>();  

            return Ok(cartDto);
        }
    }
}