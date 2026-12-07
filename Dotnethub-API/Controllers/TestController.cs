using Microsoft.AspNetCore.Mvc;

namespace Dotnethub_API.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
