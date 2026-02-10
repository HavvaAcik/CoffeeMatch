using Microsoft.AspNetCore.Mvc;
using CoffeeMatch.Models;

namespace CoffeeMatch.Controllers
{
    public class CoffeeController : Controller
    {
        
        private static List<Coffee> _coffeeMenu = new List<Coffee>
        {
            new Coffee { Id = 1, Name = "Espresso", Intensity = 5, HasMilk = false, Description = "Saf ve güçlü enerji!" },
            new Coffee { Id = 2, Name = "Latte", Intensity = 2, HasMilk = true, Description = "Yumuşak içimli, bol sütlü." },
            new Coffee { Id = 3, Name = "Americano", Intensity = 4, HasMilk = false, Description = "Su ile yumuşatılmış sert kahve." },
            new Coffee { Id = 4, Name = "Cappuccino", Intensity = 3, HasMilk = true, Description = "Süt köpüğüyle dengelenmiş lezzet." }
        };

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Result(bool sutluMu)
        {
            
            var suggestion = _coffeeMenu
                .Where(c => c.HasMilk == sutluMu)
                .OrderByDescending(c => c.Intensity) 
                .ToList();

            return View(suggestion);
        }
    }
}