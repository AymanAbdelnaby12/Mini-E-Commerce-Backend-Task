using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Core.Specifications
{
    public class ProductSpecParams
    {
        public string? Sort { set; get; }
        public int? CategoryID { set; get; } 
        public int Count { set; get; }

        private int pageSize = 10;
        public int PageSize 
        {
            get { return pageSize; }
            set { pageSize = value > 10 ? 10 : value; }
        }
        public int PageIndex { set; get; } = 1;

        private string? search;
        public string? Search
        {
            get { return search; }
            set { search = value?.ToLower(); }
        }
    }
}
