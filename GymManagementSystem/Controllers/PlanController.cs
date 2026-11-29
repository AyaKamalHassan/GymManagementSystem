using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext dbContext=new GymDbContext(); //DI
        private IPlanRepo planRepo=new PlanRepo();
        public IActionResult IndexTest()
        {
            return View(); //return view with same action name [views/plan/indexTest.cshtml]
        }


        public async Task<IActionResult> Index()
        {
           var Plans =await dbContext.Plans.ToListAsync();
            return View(Plans);
        }

    }
}
