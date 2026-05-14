using practice.Model;
using System;
using System.Collections.Generic;

using System.Text;

namespace Dap.Model
{
    internal class books
    {
   
        public int Id { get; set; }
        public string Title { get; set; }

        public int  Price { get; set; }

        public DateTime PublishDate { get; set; }

        public int AuthorId { get; set; }

   
        public Authors Author { get; set; }
        public List<Borrowings> Borrowings { get; set; } = new List<Borrowings>();

    }
}
