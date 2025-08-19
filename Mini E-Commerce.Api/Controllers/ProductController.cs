using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mini_E_Commerce.Api.Dtos;
using Mini_E_Commerce.Core.Entities;
using Mini_E_Commerce.Core.Repositories;
using Mini_E_Commerce.Core.Specifications;
using AutoMapper;

namespace Mini_E_Commerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ProductController(
            IGenericRepository<Product> productRepository,
            IGenericRepository<Category> categoryRepository,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductSpecParams Params)
        {
            var spec = new ProductWithCategorySpecification(Params);
            var products = await _productRepository.GetAllWithSpecAsync(spec);

            if (products == null || !products.Any())
                return NotFound("No products found.");

            var countSpec = new ProductCountSpecification(Params);
            var totalItems = await _productRepository.CountAsync(countSpec);

            var mappedProducts = _mapper.Map<IReadOnlyList<ProductDto>>(products);

            return Ok(new Pagination<ProductDto>(
                Params.PageIndex,
                Params.PageSize,
                totalItems,
                mappedProducts
            ));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var spec = new ProductWithCategorySpecification(id);

            var product = await _productRepository.GetEntityWithSpecAsync(spec);

            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            var mappedProduct = _mapper.Map<ProductDto>(product);
            return Ok(mappedProduct);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromForm] ProductCreateDto productDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = await _categoryRepository.GetByIdAsync(productDto.CategoryId);
            if (category == null)
                return BadRequest(new { Message = "Category not found" });

            if (productDto.Image == null || productDto.Image.Length == 0)
                return BadRequest(new { Message = "Image file is required." });

            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId,
                ImageUrl = await SaveImageAsync(productDto.Image)
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            var productResult = _mapper.Map<ProductDto>(product);
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, productResult);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductCreateDto productDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            var category = await _categoryRepository.GetByIdAsync(productDto.CategoryId);
            if (category == null)
                return BadRequest(new { Message = "Category not found" });

            _mapper.Map(productDto, product);

            if (productDto.Image != null && productDto.Image.Length > 0)
            {
                product.ImageUrl = await SaveImageAsync(productDto.Image);
            }

            _productRepository.UpdateAsync(product);
            await _productRepository.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            _productRepository.DeleteAsync(product);
            await _productRepository.SaveChangesAsync();

            return NoContent();
        }

        private async Task<string> SaveImageAsync(IFormFile image)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var request = _httpContextAccessor.HttpContext?.Request;
            var baseUrl = $"{request?.Scheme}://{request?.Host}";

            return $"{baseUrl}/images/products/{fileName}";
        }

    }
}
