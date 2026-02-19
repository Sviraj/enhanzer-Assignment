using BookManagement.Models;

namespace BookManagement.Interfaces
{
    /// <summary>
    /// Interface for book repository operations
    /// </summary>
    public interface IBookRepository
    {
        /// <summary>
        /// Get all books
        /// </summary>
        /// <returns>Collection of all books</returns>
        Task<IEnumerable<Book>> GetAllAsync();

        /// <summary>
        /// Get a book by ID
        /// </summary>
        /// <param name="id">Book identifier</param>
        /// <returns>Book if found, null otherwise</returns>
        Task<Book?> GetByIdAsync(int id);

        /// <summary>
        /// Get a book by ISBN
        /// </summary>
        /// <param name="isbn">ISBN number</param>
        /// <returns>Book if found, null otherwise</returns>
        Task<Book?> GetByIsbnAsync(string isbn);

        /// <summary>
        /// Add a new book
        /// </summary>
        /// <param name="book">Book to add</param>
        /// <returns>Added book with generated ID</returns>
        Task<Book> AddAsync(Book book);

        /// <summary>
        /// Update an existing book
        /// </summary>
        /// <param name="book">Book with updated information</param>
        /// <returns>Updated book if successful, null if not found</returns>
        Task<Book?> UpdateAsync(Book book);

        /// <summary>
        /// Delete a book by ID
        /// </summary>
        /// <param name="id">Book identifier</param>
        /// <returns>True if deleted, false if not found</returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Check if a book exists by ID
        /// </summary>
        /// <param name="id">Book identifier</param>
        /// <returns>True if exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id);
    }
}
