using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllTrainersAsync();
            return View(trainers);
        }
        #region Create

        // Create Trainer
        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }




        [HttpPost]

        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);

            }

            //true=>redirect action Index
            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Created";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email or Phone or DateOfBirth Invalid");
                return View(model);
            }

        }

        #endregion

        #region Details

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {

            var member = await _trainerService.GetTrainerDetailsAsync(id, ct: ct);

            if (member == null)
            {
                TempData["ErrorMessage"] = "trainer Not Found";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);

        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct)
        {
            //modelstate
            if (!ModelState.IsValid)
                return View(model);
            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (result)
            {

                TempData["SuccessMessage"] = "Trainer Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "faild to update");
                return View(model);
            }
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {

            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct:ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute] int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Trainer not found!";
                return RedirectToAction(nameof(Index));
            }

            bool result = await _trainerService.RemovetrainerAsync(id,ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully!";
            else
                TempData["ErrorMessage"] = "Cannot Delete this Trainer";
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
