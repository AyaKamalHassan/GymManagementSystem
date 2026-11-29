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
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository ,IMembershipRepository membershipRepository )
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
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

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct) {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));

            }
            var plan=await _planRepository.GetPlanByIdAsync(id,ct);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));

            }
            if (!plan.IsActive)
            {
                return RedirectToAction(nameof(Index));

            }
            //Active membership ??

            var hasActiveMembership =await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership) {
               
                    return RedirectToAction(nameof(Index));

                
            }
            return View(plan);

        }
        #endregion
    }
}
