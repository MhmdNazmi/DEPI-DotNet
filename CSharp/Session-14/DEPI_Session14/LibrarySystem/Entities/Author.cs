namespace LibrarySystem.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }

        #region Navigation Properties
        // One-to-Many: Author writes many Books
        public virtual ICollection<Book> Books { get; set; } = new HashSet<Book>();
        #endregion
    }
}
