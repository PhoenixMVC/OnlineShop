using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.Common.Helpers
{
    public class PagedList<T> : List<T>
    {
      public string PageNumber { get; set; }
      public string Sort { get; set; }
      public string SortField { get; set; }
      public string IsSortAescending { get; set; }
      public string SearchStringField { get; set; }
      public string RecordsPerPage { get; set; }
  
    }
}
