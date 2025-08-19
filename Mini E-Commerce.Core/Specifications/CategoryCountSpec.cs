using Mini_E_Commerce.Core.Entities;

namespace Mini_E_Commerce.Core.Specifications
{
    public class CategoryCountSpecification : BaseSpecifications<Category>
    {
        public CategoryCountSpecification(PaginationParams param)
            : base(x =>
                string.IsNullOrEmpty(param.Search) || x.Name.ToLower().Contains(param.Search.ToLower())
            )
        { 
        }
    }
}
