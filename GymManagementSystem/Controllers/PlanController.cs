using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
        //private readonly IPlanRepository _planRepository;
        //private readonly IMembershipRepository _membershipRepository;

        //public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        //{
        //    _planRepository = planRepository;
        //    _membershipRepository = membershipRepository;
        //}
        public PlanController(IPlanService planService)
        {
            _planService = planService;
            
        }


        public async Task<IActionResult> Index()
        {
           
            var PlansViewModels=await _planService.GetAllPlansAsync();
            return View(PlansViewModels);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Cann not Be Edit";
                return RedirectToAction(nameof(Index));
            }

            var planResult = await _planService.GetPlanToUpdateAsync(id,ct);
            if (planResult == null) {

                TempData["ErrorMessage"] = "This Plan Can Not Be Updated";
                return RedirectToAction(nameof(Index));
            }
             
            return View(planResult);
        }

        [HttpPost]
       // [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            // Validate Model State
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

         var UpdatePlanResult= await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);



            if (UpdatePlanResult)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
               
            }
            else
            {
                ModelState.AddModelError(string.Empty, "plan failed to update");
                return View(UpdatedPlan);

            }
        }
        #endregion


        #region Toggle Status
        [HttpPost]
        public async Task<IActionResult> ToggleStatus( [FromRoute]int id,CancellationToken ct) {

            var result = await _planService.ToggleStatusAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "plan status changed";
            }
            else
                TempData["ErrorMessage"] = "Failed to change status";

            return RedirectToAction(nameof(Index));

        }
        #endregion
    }
} 