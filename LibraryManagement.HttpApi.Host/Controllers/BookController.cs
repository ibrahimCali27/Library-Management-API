using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api")]
    public class BookController(IBookAppService bookService) : ControllerBase
    {
        [HttpPut("api/books/{bookId}/borrow")]
        public async Task<IActionResult> BorrowBookAsync(
            [FromRoute] Guid bookId)
        {
            var result = await bookService.BorrowAsync(bookId);
            return ToActionResult(result);
        }

        [HttpPut("api/borrows/{borrowId}/return")]
        public async Task<IActionResult> ReturnBookAsync(
            [FromRoute] Guid borrowId)
        {
            var result = await bookService.ReturnAsync(borrowId);
            return ToActionResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("books")]
        public async Task<IActionResult> AddBookAsync(
            [FromBody] BookCreateDto dto)
        {
            var result = await bookService.CreateAsync(dto);
            return ToActionResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("books/{id}")]
        public async Task<IActionResult> DeleteBookAsync(
            [FromRoute] Guid id)
        {
            var result = await bookService.DeleteAsync(id);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("books/{id}")]
        public async Task<IActionResult> UpdateBookAsync(
            [FromRoute] Guid id,
            [FromBody] BookUpdateDto dto
            )
        {
            var result = await bookService.UpdateAsync(id,dto);
            return ToActionResult(result);
        }

        [HttpGet("books")]
        public async Task<IActionResult> GetListAsync(
            [FromQuery] BookListSearchDto dto)
        {
            var books = await bookService.GetListAsync(dto);
            return Ok(books);
        }
        [HttpGet("books/{id}")]
        public async Task<IActionResult> GetBookAsync(
            [FromQuery] Guid id)
        {
            var book = await bookService.GetAsync(id);
            return Ok(book);
        }
        [HttpGet("borrows/me")]
        public async Task<IActionResult> ViewBorrowedBooksAsync()
        {
            var books = await bookService.GetMyBorrowsAsync();
            return Ok(books);
        }
        private IActionResult ToActionResult<T>(ApiResults<T> result)
        {
            int statusCode = int.TryParse(result.Code, out var code) ? code : 200;
            return StatusCode(statusCode, result);
        }

    }
}