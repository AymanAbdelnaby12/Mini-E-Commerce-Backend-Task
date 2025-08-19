using Mini_E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Core.Specifications
{
    public interface ISpecifications<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { set; get; }
        public List<Expression<Func<T, object>>> Includes { set; get; }
        List<Func<IQueryable<T>, IQueryable<T>>> IncludeStrings { get; set; }
        public Expression<Func<T, object>> OrderBy { set; get; } 
        public Expression<Func<T, object>> OrderByDesc { set; get; } 
        public int Skip { set; get; } 
        public int Take { set; get; }

        public bool IsPaginationEnabled { set; get; }
    }
}
