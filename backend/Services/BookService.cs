using BookManagement.DTOs;
using BookManagement.Interfaces;
using BookManagement.Models;

namespace BookManagement.Services
{
    /// <summary>
    /// Service implementation for book business logic
    /// </summary>
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<BookService> _logger;

        public BookService(IBookRepository bookRepository, ILogger<BookService> logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<BookDTO>> GetAllBooksAsync()
        {
            _logger.LogInformation("Retrieving all books");
            var books = await _bookRepository.GetAllAsync();
            return books.Select(MapToDTO);
        }

        public async Task<BookDTO?> GetBookByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving book with ID: {BookId}", id);
            var book = await _bookRepository.GetByIdAsync(id);
            return book != null ? MapToDTO(book) : null;
        }

        public async Task<BookDTO> CreateBookAsync(CreateBookDTO createBookDto)
        {
            _logger.LogInformation("Creating new book: {BookTitle}", createBookDto.Title);

            // Check for duplicate ISBN
            var existingBook = await _bookRepository.GetByIsbnAsync(createBookDto.ISBN);
            if (existingBook != null)
            {
                _logger.LogWarning("Book with ISBN {ISBN} already exists", createBookDto.ISBN);
                throw new InvalidOperationException($"A book with ISBN {createBookDto.ISBN} already exists");
            }

            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                ISBN = createBookDto.ISBN,
                PublicationDate = createBookDto.PublicationDate
            };

            var createdBook = await _bookRepository.AddAsync(book);
            _logger.LogInformation("Successfully created book with ID: {BookId}", createdBook.Id);
            
            return MapToDTO(createdBook);
        }

        public async Task<BookDTO?> UpdateBookAsync(int id, UpdateBookDTO updateBookDto)
        {
            _logger.LogInformation("Updating book with ID: {BookId}", id);

            var existingBook = await _bookRepository.GetByIdAsync(id);
            if (existingBook == null)
            {
                _logger.LogWarning("Book with ID {BookId} not found", id);
                return null;
            }

            // Check if ISBN is being changed to one that already exists
            if (existingBook.ISBN != updateBookDto.ISBN)
            {
                var bookWithIsbn = await _bookRepository.GetByIsbnAsync(updateBookDto.ISBN);
                if (bookWithIsbn != null && bookWithIsbn.Id != id)
                {
                    _logger.LogWarning("Cannot update: ISBN {ISBN} already exists for another book", updateBookDto.ISBN);
                    throw new InvalidOperationException($"A book with ISBN {updateBookDto.ISBN} already exists");
                }
            }

            // Update book properties
            existingBook.Title = updateBookDto.Title;
            existingBook.Author = updateBookDto.Author;
            existingBook.ISBN = updateBookDto.ISBN;
            existingBook.PublicationDate = updateBookDto.PublicationDate;

            var updatedBook = await _bookRepository.UpdateAsync(existingBook);
            _logger.LogInformation("Successfully updated book with ID: {BookId}", id);
            
            return updatedBook != null ? MapToDTO(updatedBook) : null;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            _logger.LogInformation("Deleting book with ID: {BookId}", id);
            
            var exists = await _bookRepository.ExistsAsync(id);
            if (!exists)
            {
                _logger.LogWarning("Book with ID {BookId} not found", id);
                return false;
            }

            var deleted = await _bookRepository.DeleteAsync(id);
            if (deleted)
            {
                _logger.LogInformation("Successfully deleted book with ID: {BookId}", id);
            }
            
            return deleted;
        }

        /// <summary>
        /// Maps a Book entity to a BookDTO
        /// </summary>
        private static BookDTO MapToDTO(Book book)
        {
            return new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationDate = book.PublicationDate,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };
        }
    }
}
