using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEPI_Session11
{
    public class BookFunctions
    {
        public static string GetTitle(Book B)
            => $"Title: {B?.Title ?? string.Empty}";

        public static string GetAuthors(Book B)
        {
            string authorsList = B.Authors != null ? string.Join(", ", B.Authors) : "Unknown";
            return $"Authors: {authorsList}";
        }

        public static string GetPrice(Book B)
            => $"Price: {B.Price:C}";
    }
}
