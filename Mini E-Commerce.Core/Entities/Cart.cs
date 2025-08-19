
namespace Mini_E_Commerce.Core.Entities
{
    public class Cart: BaseEntity
    { 
        public string UserId { get; set; } 
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    }
}
