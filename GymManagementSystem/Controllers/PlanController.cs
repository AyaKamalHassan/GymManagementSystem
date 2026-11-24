using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        public IActionResult IndexTest()
        {
            return View(); //return view with same action name [views/plan/indexTest.cshtml]
        }

    }
}
