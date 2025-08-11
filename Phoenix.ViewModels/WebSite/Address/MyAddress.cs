using System;
using System.Collections.Generic;
using System.Text;

namespace Phoenix.ViewModels.WebSite.Address
{
   public class MyAddress
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int CityId { get; set; }
        public string? CityName { get; set; }

        public int ProvinceId { get; set; }
        public string? ProvinceName { get; set; }
        public string? ZipCode { get; set; }
        public string? CountiuedAddress { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }

    }
}
