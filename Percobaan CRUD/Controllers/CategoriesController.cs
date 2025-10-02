using Microsoft.AspNetCore.Mvc;

namespace PercobaanCRUD.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
