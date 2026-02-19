namespace BookManagement.Models
{
    /// <summary>
    /// Represents a book entity in the system
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Unique identifier for the book
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Title of the book
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Author of the book
        /// </summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>
        /// International Standard Book Number
        /// </summary>
        public string ISBN { get; set; } = string.Empty;

        /// <summary>
        /// Date when the book was published
        /// </summary>
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Date when the book was created in the system
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Date when the book was last updated
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
