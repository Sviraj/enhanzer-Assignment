using BookManagement.Interfaces;
using BookManagement.Models;
using System.Collections.Concurrent;

namespace BookManagement.Repositories
{
    /// <summary>
    /// In-memory implementation of the book repository
    /// </summary>
    public class BookRepository : IBookRepository
    {
        private readonly ConcurrentDictionary<int, Book> _books;
        private int _nextId;
        private readonly object _lock = new object();

        public BookRepository()
        {
            _books = new ConcurrentDictionary<int, Book>();
            _nextId = 1;
            
            // Seed with some initial data
            SeedData();
        }

        /// <summary>
        /// Seeds the repository with initial sample data
        /// </summary>
        private void SeedData()
        {
            var sampleBooks = new List<Book>
            {
                new Book
                {
                    Id = _nextId++,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    ISBN = "978-0132350884",
                    PublicationDate = new DateTime(2008, 8, 1),
                    CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Id = _nextId++,
                    Title = "The Pragmatic Programmer",
                    Author = "Andrew Hunt and David Thomas",
                    ISBN = "978-0135957059",
                    PublicationDate = new DateTime(2019, 9, 13),
                    CreatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Id = _nextId++,
                    Title = "Design Patterns",
                    Author = "Erich Gamma",
                    ISBN = "978-0201633610",
                    PublicationDate = new DateTime(1994, 10, 31),
                    CreatedAt = DateTime.UtcNow
                }
            };

            foreach (var book in sampleBooks)
            {
                _books.TryAdd(book.Id, book);
            }
        }

        public Task<IEnumerable<Book>> GetAllAsync()
        {
            var books = _books.Values.OrderBy(b => b.Title).ToList();
            return Task.FromResult<IEnumerable<Book>>(books);
        }

        public Task<Book?> GetByIdAsync(int id)
        {
            _books.TryGetValue(id, out var book);
            return Task.FromResult(book);
        }

        public Task<Book?> GetByIsbnAsync(string isbn)
        {
            var book = _books.Values.FirstOrDefault(b => 
                b.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(book);
        }

        public Task<Book> AddAsync(Book book)
        {
            lock (_lock)
            {
                book.Id = _nextId++;
                book.CreatedAt = DateTime.UtcNow;
                book.UpdatedAt = null;
                
                _books.TryAdd(book.Id, book);
                return Task.FromResult(book);
            }
        }

        public Task<Book?> UpdateAsync(Book book)
        {
            if (!_books.ContainsKey(book.Id))
            {
                return Task.FromResult<Book?>(null);
            }

            book.UpdatedAt = DateTime.UtcNow;
            _books[book.Id] = book;
            return Task.FromResult<Book?>(book);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var removed = _books.TryRemove(id, out _);
            return Task.FromResult(removed);
        }

        public Task<bool> ExistsAsync(int id)
        {
            var exists = _books.ContainsKey(id);
            return Task.FromResult(exists);
        }
    }
}
