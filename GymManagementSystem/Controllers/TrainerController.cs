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


    }
}
