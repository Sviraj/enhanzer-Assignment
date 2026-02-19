using BookManagement.DTOs;

namespace BookManagement.Interfaces
{
    /// <summary>
    /// Interface for book business logic operations
    /// </summary>
    public interface IBookService
    {
        /// <summary>
        /// Get all books
        /// </summary>
        /// <returns>Collection of book DTOs</returns>
        Task<IEnumerable<BookDTO>> GetAllBooksAsync();

        /// <summary>
        /// Get a book by ID
        /// </summary>
        /// <param name="id">Book identifier</param>
        /// <returns>Book DTO if found, null otherwise</returns>
        Task<BookDTO?> GetBookByIdAsync(int id);

        /// <summary>
        /// Create a new book
        /// </summary>
        /// <param name="createBookDto">Book creation data</param>
        /// <returns>Created book DTO</returns>
        Task<BookDTO> CreateBookAsync(CreateBookDTO createBookDto);

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="id">Book identifier</param>
        /// <param name="updateBookDto">Book update data</param>
        /// <returns>Updated book DTO if successful, null if not found</returns>
        Task<BookDTO?> UpdateBookAsync(int id, UpdateBookDTO updateBookDto);

        /// <summary>
        /// Delete a book
        /// </summary>
        /// <param name="id">Book identifier</param>
        /// <returns>True if deleted, false if not found</returns>
        Task<bool> DeleteBookAsync(int id);
    }
}
