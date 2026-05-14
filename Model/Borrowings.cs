using Dap.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace practice.Model
{
    internal class Borrowings
    {
        public int Id { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public int MemberId { get; set; }
        public int BookId { get; set; }

        public Members Member { get; set; }
        public books Book
        {
            get; set;
        }
    }
}
