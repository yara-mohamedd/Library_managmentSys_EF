using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Dap.Model
{
    internal class Authors
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }
        public List<books> Books { get; set; } = new List<books>();

    }
}
