namespace LibrarySystem.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;

        #region Foreign Keys & Navigation Properties
        // Many-to-One: Book belongs to one Author
        public int AuthorId { get; set; }
        public virtual Author Author { get; set; } = null!;

        // Many-to-Many with Borrower (through Loan)
        public virtual ICollection<Loan> Loans { get; set; } = new HashSet<Loan>();
        #endregion
    }
}
