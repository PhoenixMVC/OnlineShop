using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Phoenix.GeneNHealth.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class HomeController : Controller
    {

        public HomeController( )
        {

        }

        public async Task<IActionResult> Index()
        {          
            return View();
        }

    }
}