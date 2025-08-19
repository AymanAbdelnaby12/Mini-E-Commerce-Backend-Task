using Microsoft.EntityFrameworkCore;
using Mini_E_Commerce.Core.Entities;

namespace Mini_E_Commerce.Core.Specifications
{
    public class CartWithItemsAndProductsSpec : BaseSpecifications<Cart>
    {
        public CartWithItemsAndProductsSpec(string userId)
            : base(c => c.UserId == userId)
        {
            AddInclude(q => q.Include(c => c.Items)
                             .ThenInclude(i => i.Product));
        }
    }
}
