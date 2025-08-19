using Mini_E_Commerce.Core.Entities;

namespace Mini_E_Commerce.Core.Specifications
{
    public class ProductCountSpecification : BaseSpecifications<Product>
    {
        public ProductCountSpecification(ProductSpecParams param)
            : base(x =>
                (string.IsNullOrEmpty(param.Search) || x.Name.ToLower().Contains(param.Search)) &&
                (!param.CategoryID.HasValue || x.CategoryId == param.CategoryID)
            )
        {

        }
    }
}
