namespace LibrarySystem.Entities
{
    public class Borrower
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime MembershipDate { get; set; }

        #region Navigation Properties
        // Many-to-Many with Book (through Loan)
        public virtual ICollection<Loan> Loans { get; set; } = new HashSet<Loan>();
        #endregion
    }
}
