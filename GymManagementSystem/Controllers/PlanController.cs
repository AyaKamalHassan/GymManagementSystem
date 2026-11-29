using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        //private GymDbContext dbContext=new GymDbContext(); //DI
      //  private readonly IPlanRepository _planRepository = new PlanRepository();

        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository )
        {
            _planRepository = planRepository;
        }
        public IActionResult IndexTest()
        {
            return View(); //return view with same action name [views/plan/indexTest.cshtml]
        }


        public async Task<IActionResult> Index([FromServices] IPlanRepository planRepository)
        {
            var Plans = await _planRepository.GetAllPlansAsync();
            return View(Plans);
        }

    }
}
