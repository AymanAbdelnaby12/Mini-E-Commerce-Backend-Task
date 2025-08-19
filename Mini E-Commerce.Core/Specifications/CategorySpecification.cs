using Mini_E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Core.Specifications
{
    public class CategorySpecification : BaseSpecifications<Category>
    {
        public CategorySpecification(PaginationParams param)
            : base(x => true)  
        {
            ApplyPagination(param.PageSize * (param.PageIndex - 1), param.PageSize);
            AddOrderBy(x => x.Name); 
        }
        public CategorySpecification(int id)
            : base(x => x.Id == id)
        {
        }
    }
}
