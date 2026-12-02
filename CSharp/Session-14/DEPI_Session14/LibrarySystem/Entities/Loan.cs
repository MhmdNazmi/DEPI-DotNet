namespace LibrarySystem.Entities
{
    public class Loan
    {
        public int BookId { get; set; }
        public int BorrowerId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        #region Navigation Properties
        public virtual Book Book { get; set; } = null!;
        public virtual Borrower Borrower { get; set; } = null!;
        #endregion
    }
}
