using Microsoft.AspNetCore.Mvc;

namespace Klub_Finder.Controllers
{
    public class FoodAndDrinks : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
