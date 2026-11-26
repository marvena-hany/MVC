using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Repositories.Interfaces;

namespace MVC.Controllers
{
    public class planController : Controller
    {
       private readonly IPlanRepository _PlanRepository;
        public planController(IPlanRepository planRepository)
        {
            planRepository = planRepository;
        }
                
      
        public async Task<IActionResult>Index()
        {
            //var plans =await dbContext.Plans.ToListAsync();
            // return View(plans);
            return View();
        }
    }
}
