using Dap.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace practice.Model
{
    internal class Members
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public ICollection<books> books {  get; set; } = new List<books>();
        public List<Borrowings> Borrowings { get; set; } = new List<Borrowings>();
    }
}

