using Klub_Finder.Models;
using Microsoft.AspNetCore.Mvc;

namespace Klub_Finder.Controllers
{
    public class CreateAccountController : Controller
    {
        private readonly Klub_Finder _context;
        public CreateAccountController(Klub_Finder context) 
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAccount createAccount)
        {
            if (ModelState.IsValid)
            {
                _context.Add(createAccount);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }

            return View(createAccount);
        }


    }
}
