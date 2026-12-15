using LibraryManagementSystem.API.DTOs.Books;
using LibraryManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryManagementSystem.API.Constants;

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

        // GET : api/books
        // GET : api/books?searchTerm=clean
        // GET : api/books?category=Programming
        // GET : api/books?availability=Available
        [HttpGet]
        public async Task<IActionResult> GetAllBooks([FromQuery] BookSearchDto filter)
        {
            var books = await _bookService.SearchBooksAsync(filter);

            return Ok(books);
        }

        // GET: api/books/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid book ID."
                });
            }

            var book = await _bookService.GetBookByIdAsync(id);

            if(book == null)
            {
                return NotFound(new
                {
                    message = "Book not found."
                });
            }

            return Ok(book);
        }

        // POST: api/books
        [Authorize(Roles = UserRoles.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] CreateBookDto dto)
        {
            try
            {
                var book = await _bookService.CreateBookAsync(dto);

                return CreatedAtAction(
                    nameof(GetBookById),
                    new { id = book.Id },
                    book);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/books/{id}
        [Authorize(Roles = UserRoles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto dto)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid book ID."
                });
            }

            try
            {
                var book = await _bookService.UpdateBookAsync(id, dto);

                if(book == null)
                {
                    return NotFound(new
                    {
                        message = "Book not found."
                    });
                }

                return Ok(book);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/books/{id}
        [Authorize(Roles = UserRoles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if(id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid book ID."
                });
            }

            try
            {
                bool deleted = await _bookService.DeleteBookAsync(id);

                if(!deleted)
                {
                    return NotFound(new
                    {
                        message = "Book not found."
                    });
                }

                return Ok(new
                {
                    message = "Book deleted successfully."
                });
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
