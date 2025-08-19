using Mini_E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Core.Specifications
{
    public class BaseSpecifications<T> : ISpecifications<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { set; get; } //automatically implemented property
        public List<Expression<Func<T, object>>> Includes { set; get; }
        public List<Func<IQueryable<T>, IQueryable<T>>> IncludeStrings { get; set; }
        public Expression<Func<T, object>> OrderBy { set; get; }
        public Expression<Func<T, object>> OrderByDesc { set; get; }
        public int Skip { set; get; }
        public int Take { set; get; }
        public bool IsPaginationEnabled { set; get; }
        public BaseSpecifications()
        {
            Includes = new List<Expression<Func<T, object>>>();
            IncludeStrings = new List<Func<IQueryable<T>, IQueryable<T>>>();
        }
        //constructor for GetByIdAsync method
        public BaseSpecifications(Expression<Func<T, bool>> criterisExpression)
        {
            Criteria = criterisExpression;
            Includes = new List<Expression<Func<T, object>>>();
            IncludeStrings = new List<Func<IQueryable<T>, IQueryable<T>>>();
        }
        public void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        public void AddOrderByDesc(Expression<Func<T, object>> orderByDescExpression)
        {
            OrderByDesc = orderByDescExpression;
        }

        public void ApplyPagination(int skip, int take)
        {
            IsPaginationEnabled = true;
            Skip = skip;
            Take = take;
        }
        public void AddInclude(Func<IQueryable<T>, IQueryable<T>> includeExpression)
        {
            IncludeStrings.Add(includeExpression);
        }
    }
}
