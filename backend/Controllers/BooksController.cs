using BookManagement.DTOs;
using BookManagement.Interfaces;
using BookManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Controllers
{
    /// <summary>
    /// Controller for managing books
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        /// <summary>
        /// Get all books
        /// </summary>
        /// <returns>List of all books</returns>
        /// <response code="200">Returns the list of books</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<BookDTO>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<BookDTO>>>> GetAllBooks()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return Ok(new ApiResponse<IEnumerable<BookDTO>>(books, "Books retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all books");
                return StatusCode(500, new ApiResponse<IEnumerable<BookDTO>>("An error occurred while retrieving books"));
            }
        }

        /// <summary>
        /// Get a specific book by ID
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>The requested book</returns>
        /// <response code="200">Returns the requested book</response>
        /// <response code="404">If the book is not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BookDTO>>> GetBook(int id)
        {
            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                
                if (book == null)
                {
                    return NotFound(new ApiResponse<BookDTO>($"Book with ID {id} not found"));
                }

                return Ok(new ApiResponse<BookDTO>(book, "Book retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID: {BookId}", id);
                return StatusCode(500, new ApiResponse<BookDTO>("An error occurred while retrieving the book"));
            }
        }

        /// <summary>
        /// Create a new book
        /// </summary>
        /// <param name="createBookDto">Book creation data</param>
        /// <returns>The created book</returns>
        /// <response code="201">Returns the newly created book</response>
        /// <response code="400">If the book data is invalid</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BookDTO>>> CreateBook([FromBody] CreateBookDTO createBookDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(new ApiResponse<BookDTO>("Validation failed", errors));
            }

            try
            {
                var book = await _bookService.CreateBookAsync(createBookDto);
                return CreatedAtAction(
                    nameof(GetBook), 
                    new { id = book.Id }, 
                    new ApiResponse<BookDTO>(book, "Book created successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation while creating book");
                return BadRequest(new ApiResponse<BookDTO>(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book");
                return StatusCode(500, new ApiResponse<BookDTO>("An error occurred while creating the book"));
            }
        }

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <param name="updateBookDto">Book update data</param>
        /// <returns>The updated book</returns>
        /// <response code="200">Returns the updated book</response>
        /// <response code="400">If the book data is invalid</response>
        /// <response code="404">If the book is not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<BookDTO>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BookDTO>>> UpdateBook(int id, [FromBody] UpdateBookDTO updateBookDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(new ApiResponse<BookDTO>("Validation failed", errors));
            }

            try
            {
                var book = await _bookService.UpdateBookAsync(id, updateBookDto);
                
                if (book == null)
                {
                    return NotFound(new ApiResponse<BookDTO>($"Book with ID {id} not found"));
                }

                return Ok(new ApiResponse<BookDTO>(book, "Book updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation while updating book with ID: {BookId}", id);
                return BadRequest(new ApiResponse<BookDTO>(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book with ID: {BookId}", id);
                return StatusCode(500, new ApiResponse<BookDTO>("An error occurred while updating the book"));
            }
        }

        /// <summary>
        /// Delete a book
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Success status</returns>
        /// <response code="200">If the book was deleted successfully</response>
        /// <response code="404">If the book is not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteBook(int id)
        {
            try
            {
                var deleted = await _bookService.DeleteBookAsync(id);
                
                if (!deleted)
                {
                    return NotFound(new ApiResponse<object>($"Book with ID {id} not found"));
                }

                return Ok(new ApiResponse<object>(new { id }, "Book deleted successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with ID: {BookId}", id);
                return StatusCode(500, new ApiResponse<object>("An error occurred while deleting the book"));
            }
        }
    }
}
