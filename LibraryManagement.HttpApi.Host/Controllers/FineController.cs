using LibraryManagement.Application.BusinessLayer.AppService;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FineController : ControllerBase
    {
        private readonly ICurrentUserService _userAppService;
        private readonly IFineAppService _fineService;

        public FineController(IFineAppService fineService, ICurrentUserService userAppService)
        {
            _fineService = fineService;
            _userAppService = userAppService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("fines/create")]
        public async Task<IActionResult> CreateFine()
        {
            var result = await _fineService.CreateAsync();

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("fines/update")]
        public async Task<IActionResult> UpdateFine()
        {
            var result = await _fineService.UpdateAsync();
            return Ok(result);
        }
        [Authorize]
        [HttpPut("pay-fine/{UserBookId}")]
        public async Task<IActionResult> PayFine(Guid UserBookId, PayFineDto dto)
        {
            var result = await _fineService.PayAsync(UserBookId, dto);
            return Ok(result);
        }
        [Authorize]
        [HttpPost("fines/me")]
        [HttpGet("me")]
        [HttpGet]
        public async Task<ActionResult<List<FineDto>>> GetFinesAsync([FromQuery] Guid userId)
        {
            var currentUserId = _userAppService.GetRequiredUserId(); // or claim lookup
            var isAdmin = User.IsInRole("Admin");
            
            
            if (userId != currentUserId)
            {
                if (!isAdmin)
                {
                    return Forbid();
                }

                var adminFines = await _fineService.ViewAsync(userId);
                return Ok(adminFines);
            }
            var myFines = await _fineService.ViewAsync(currentUserId);
            return Ok(myFines);

        }
    }
}
