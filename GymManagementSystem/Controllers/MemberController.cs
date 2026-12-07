using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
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


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct)
        {
            //model state?
            if (!ModelState.IsValid)
            {
                return View(model);

            }

            //service
            var result = await _memberService.CreateMemberAsync(model, ct);
            //true=>redirect action Index
            if(result)
            {
                TempData["SuccessMessage"] = "Member Created";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email or Phone or DateOfBirth Invalid");
                return View(model);
            }
            //false=>view+ invalid model
        }


        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct) {

            var member =await _memberService.GetMemberToUpdateAsync(id,ct);
            if (member == null) {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            
            }
            else
            {
                return View(member);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            //modelstate
            if(!ModelState.IsValid)
                return View(model);
            var result = await  _memberService.UpdateMemberAsync(id,model, ct);
            if (result) {

                TempData["SuccessMessage"] = "Member Updated";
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
        public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken ct) { 
        
            var member=await _memberService.GetMemberDetailsAsync(id,ct);
            if (member == null) {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirm(int id,CancellationToken ct)
        {
            //service
            if (id <= 0) {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            var result=await _memberService.RemoveMemberAsync(id,ct);
            if (result) {
                TempData["SuccessMessage"] = "Member Delete";
                return RedirectToAction(nameof(Index));

            }
            else
            {
                TempData["ErrorMessage"] = "Member Can Not Deleted";
                return RedirectToAction(nameof(Index));
            }

        }
        #endregion

    }
}
