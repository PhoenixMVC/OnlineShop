using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.ViewModels.AdminPanel.Role
{
    public class ListEditRoutRole
    {
        public List<RouteId> items { get; set; }
        public string roleId { get; set; }
    }

    public class RouteId
    {
        public string Id { get; set; }
    }
}
