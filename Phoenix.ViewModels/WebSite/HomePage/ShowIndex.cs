using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.ViewModels.WebSite.HomePage
{
    public class ShowIndex
    {
        public IEnumerable<HomeProduct> NewProducts { get; set; }
        public IEnumerable<HomeProduct> FirstProducts { get; set; }
        public IEnumerable<HomeProduct> LastProducts { get; set; }
        public string? SliderImageName { get; set; }
    }
}
public class HomeProduct
{
    public int Id { get; set; }
    public string? PersianName { get; set; }
    public string? Code { get; set; }
    public string? ImageName { get; set; }
    public int DiscountType { get; set; }
    public int Price { get; set; }
    public int DiscountPrice { get { return Price * DiscountType/ 100; } }
}

