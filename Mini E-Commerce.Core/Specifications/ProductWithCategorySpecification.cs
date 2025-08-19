using Mini_E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Core.Specifications
{
    public class ProductWithCategorySpecification : BaseSpecifications<Product>
    {
        public ProductWithCategorySpecification(ProductSpecParams param)
            :base(x => 
            (string.IsNullOrEmpty(param.Search) || x.Name.ToLower().Contains(param.Search)) 
            &&(!param.CategoryID.HasValue || x.CategoryId == param.CategoryID))
        { 
            Includes.Add(x => x.Category);  
            if (!string.IsNullOrEmpty(param.Sort))
            {
                switch (param.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(x => x.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDesc(x => x.Price);
                        break;
                    default:
                        AddOrderBy(x => x.Name);
                        break;
                }
            }
            else
            {
                AddOrderBy(x => x.Name);
            }
            ApplyPagination(param.PageSize * (param.PageIndex - 1), param.PageSize);

        } 
        public ProductWithCategorySpecification(int id)
            : base(x => x.Id == id)
        {
            Includes.Add(x => x.Category);
        }
    } 
}
