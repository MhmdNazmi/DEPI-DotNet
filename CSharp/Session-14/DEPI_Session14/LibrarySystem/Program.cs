using LibrarySystem.Data;
using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Sample Entities Setup
            var author = new Author
            {
                Name = "Robert C. Martin",
                BirthDate = new DateTime(1952, 12, 5)
            };

            var book = new Book
            {
                Title = "Clean Code",
                ISBN = "978-0132350884",
                Author = author
            };

            var borrower = new Borrower
            {
                Name = "Sara Mohamed",
                MembershipDate = DateTime.UtcNow.AddMonths(-6)
            };

            var loan = new Loan
            {
                Book = book,
                Borrower = borrower,
                LoanDate = DateTime.UtcNow,
                ReturnDate = DateTime.UtcNow.AddDays(14)
            };
            #endregion

            #region DbContext Operations
            using var dbContext = new ApplicationDbContext();

            //dbContext.Authors.Add(author);
            //dbContext.Books.Add(book);
            //dbContext.Borrowers.Add(borrower);
            //dbContext.Loans.Add(loan);
            //dbContext.SaveChanges();

            //var loans = dbContext.Loans
            //    .Include(l => l.Book)
            //    .ThenInclude(b => b.Author)
            //    .Include(l => l.Borrower)
            //    .ToList();

            Console.WriteLine("Library System EF Core Model Configured.");
            Console.WriteLine($"Sample Loan: {loan.Borrower.Name} borrowed '{loan.Book.Title}' by {loan.Book.Author.Name}");
            #endregion
        }
    }
}
