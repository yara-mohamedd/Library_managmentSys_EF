using Dap.Model;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;
using practice.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dap.Data
{
    internal class AppDbContext : DbContext
    {

        public DbSet<books> Books { get; set; }
        public DbSet<Authors> Authors { get; set; }
        public DbSet<Borrowings> Borrowings { get; set; }
        public DbSet<Members> Members { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=DESKTOP-BEFS9U4;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

    }
    }

