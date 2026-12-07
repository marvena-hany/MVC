using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata;
using MVC.Services.Classess;
using MVC.Services.Interfaces;
using MVC.ViewModels.Memberships;


namespace MVC.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
           _memberShipService = memberShipService;
        }

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _memberShipService.GetAllMembershipsAsync(ct));
        #endregion
        #region Create
        [HttpGet]
        public async Task<IActionResult> Create( int memberId,CancellationToken ct)
        {
         await PopulateDropdownAsync(ct);
            return View(new CreateMemberShipViewModel {MemberId=memberId,StartDate=DateTime.Today} );
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _memberShipService.CreateMemberShipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can Not Create This Membership");
            }

            await PopulateDropdownAsync(ct);
            return View(model);
        }
        #endregion
        #region cancle
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _memberShipService.cancelMembershipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Cancelled";
            }
            else
            {
                TempData["ErrorMessage"] = "Can Not Cancel This Membership";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
        private async Task PopulateDropdownAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetAllMemberssForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetAllPlansForDropDownAsync(ct), "Id", "Name");
        }
    }
}
