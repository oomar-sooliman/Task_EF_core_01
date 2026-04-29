using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01_02
{
    public class Book
    {
        // EF Core convention: property named "Id" or "BookId" becomes the Primary Key
        public int Id { get; set; }
 
        public string Title { get; set; }
 
        // ISBN is a unique identifier for books
        public string ISBN { get; set; }
 
        public decimal Price { get; set; }
 
        public int NumberOfPages { get; set; }
 
        public int YearPublished { get; set; }
 
        public bool IsInStock { get; set; }
 
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
 
        // Navigation Properties
        public Author Author { get; set; }
        public Category Category { get; set; }
    }
}
