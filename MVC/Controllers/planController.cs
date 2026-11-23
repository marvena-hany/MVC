using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;

namespace MVC.Controllers
{
    public class planController : Controller
    {
        private GymDbContext dbContext = new();
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult>Index()
        { 
         var plans =await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
