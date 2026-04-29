using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01_02
{
    public class Author
    {
        // EF Core convention: "Id" or "AuthorId" => Primary Key
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Biography { get; set; }

        public DateTime DateOfBirth { get; set; }

        // Navigation Properties
        // One Author can have many Books (one-to-many)
        public ICollection<Book> Books { get; set; }
    }
}