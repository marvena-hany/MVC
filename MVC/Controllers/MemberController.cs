using Microsoft.AspNetCore.Mvc;
using MVC.Services.Interfaces;

namespace MVC.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task< IActionResult> Index(CancellationToken ct)
        {
            var Members = await _memberService.GetMembersAsync(ct);
            return View(Members);
        }
    }
}
