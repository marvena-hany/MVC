using Microsoft.AspNetCore.Mvc;
using MVC.Services.Classess;
using MVC.Services.Interfaces;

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
    }
}
