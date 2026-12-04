using LibraryManagement.Application.Contracts;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BookController(IBookAppService bookService) : ControllerBase
    {
        [HttpPut("borrow-book/{bookId:int}")]
        public async Task<IActionResult> BorrowBookAsync(
            [FromRoute] int bookId)
        {
            var result = await bookService.BorrowBookAsync(bookId);
            return ToActionResult(result);
        }

        [HttpPut("return-book")]
        public async Task<IActionResult> ReturnBookAsync(
            [FromBody] BookReturnDto dto)
        {
            var result = await bookService.ReturnBookAsync(dto);
            return ToActionResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("add-book")]
        public async Task<IActionResult> AddBookAsync(
            [FromBody] BookCreateDto dto)
        {
            var result = await bookService.BookCreateAsync(dto);
            return ToActionResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete-book/{id:int}")]
        public async Task<IActionResult> DeleteBookAsync(
            [FromRoute] int id)
        {
            var result = await bookService.DeleteBookAsync(id);
            return ToActionResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update-book/{id:int}")]
        public async Task<IActionResult> UpdateBookAsync(
            [FromRoute] int id,
            [FromBody] BookUpdateDto dto
            )
        {
            var result = await bookService.UpdateBookAsync(dto);
            return ToActionResult(result);
        }

        [HttpGet("view-books")]
        public async Task<IActionResult> ViewBooksAsync(
            [FromQuery] BookListFilterDto dto)
        {
            var books = await bookService.ViewBookAsync(dto);
            return Ok(books);
        }

        [HttpGet("view-borrowed-books")]
        public async Task<IActionResult> ViewBorrowedBooksAsync()
        {
            var books = await bookService.ViewBorrowedBookAsync();
            return Ok(books);
        }
        private IActionResult ToActionResult<T>(ApiResult<T> result)
        {
            int statusCode = int.TryParse(result.Code, out var code) ? code : 200;
            return StatusCode(statusCode, result);
        }

    }
}