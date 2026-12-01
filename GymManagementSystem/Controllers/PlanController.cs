using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index([FromServices] IPlanRepository planRepository)
        {
            var Plans = await _planRepository.GetAllPlansAsync();
            return View(Plans);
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

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Cann not Be Edit";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Cann not Be Edit";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMembership)
            {
                TempData["ErrorMessage"] = "Plan Cann not Be Edit";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Plan UpdatedPlan, CancellationToken ct)
        {
            // Validate Model State
            if (ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edit";
                return RedirectToAction(nameof(Index));
            }

            var HasActiveMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasActiveMembership)
            {
                TempData["ErrorMessage"] = "This plan can not be edit";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(plan, ct);
            if (result == 0)
            {
                ModelState.AddModelError(string.Empty, "plan failed to update");
                return View(UpdatedPlan);
            }
            else
            {
              //  return View(UpdatedPlan); over posting => if post success =>Redirect 

                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index)); 
            }
        }
        #endregion
    }
} 