
using LibraryManagementSystem.API.Constants;
using LibraryManagementSystem.API.DTOs.Books;
using LibraryManagementSystem.API.DTOs.Common;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAllBooks(
            [FromQuery] BookSearchDto filter)
        {
            var books = await _bookService.SearchBooksAsync(filter);

            return Ok(books);
        }

        // GET: api/books/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid book ID.",
                    StatusCode = 400
                });
            }

            var book = await _bookService.GetBookByIdAsync(id);

            if (book == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Book not found.",
                    StatusCode = 404
                });
            }

            return Ok(book);
        }

        // POST: api/books
        [Authorize(Roles = UserRoles.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateBook(
            [FromBody] CreateBookDto dto)
        {
            var book = await _bookService.CreateBookAsync(dto);

            return CreatedAtAction(
                nameof(GetBookById),
                new { id = book.Id },
                book);
        }

        // PUT: api/books/{id}
        [Authorize(Roles = UserRoles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBook(
            int id,
            [FromBody] UpdateBookDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid book ID.",
                    StatusCode = 400
                });
            }

            var book = await _bookService.UpdateBookAsync(id, dto);

            if (book == null)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = "Book not found.",
                    StatusCode = 404
                });
            }

            return Ok(book);
        }

        // DELETE: api/books/{id}
        [Authorize(Roles = UserRoles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiErrorResponseDto
                {
                    Message = "Invalid book ID.",
                    StatusCode = 400
                });
            }

            var result = await _bookService.TryDeleteBookAsync(id);

            if (result.StatusCode == StatusCodes.Status404NotFound)
            {
                return NotFound(new ApiErrorResponseDto
                {
                    Message = result.ErrorMessage ?? "Book not found.",
                    StatusCode = 404
                });
            }

            if (!result.Success)
            {
                return Conflict(new ApiErrorResponseDto
                {
                    Message = result.ErrorMessage ?? "This book cannot be deleted because it has issue history or is currently issued.",
                    StatusCode = 409
                });
            }

            return Ok(new
            {
                message = "Book deleted successfully."
            });
        }
    }
}
