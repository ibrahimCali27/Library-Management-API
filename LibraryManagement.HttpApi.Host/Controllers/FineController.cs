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
        private readonly IFineAppService _fineService;

        public FineController(IFineAppService fineService)
        {
            _fineService = fineService;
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
        public async Task<IActionResult> PayFine(int UserBookId, PayFineDto dto)
        {
            var result = await _fineService.PayAsync(UserBookId, dto);
            return Ok(result);
        }
        [Authorize]
        [HttpPost("fines/me")]
        public async Task<IActionResult> ViewFine([FromBody] ViewFineDto dto)
        {
            var fines = await _fineService.ViewAsync(dto);

            return Ok(fines);
        }
    }
}
