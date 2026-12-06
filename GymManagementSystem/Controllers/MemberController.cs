using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        //Get All Member 
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var member =await _memberService.GetAllMembersAsync(ct);
            return View(member);
        }

        //Get Member Details

        public async Task<IActionResult> Details([FromRoute]int id ,CancellationToken ct) {

            var member =await _memberService.GetMemberDetailsAsync(id, ct);

            if (member == null) {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        //Creating Member 
        #region Creat
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }


       // [HttpPost]

        #endregion


    }
}
