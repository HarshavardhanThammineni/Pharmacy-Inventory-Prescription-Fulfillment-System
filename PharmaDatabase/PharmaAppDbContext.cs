using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PharmaComponents.Models;

namespace PharmaDatabase
{
    public class PharmaAppDbContext :IdentityDbContext<Users>
    {
        public PharmaAppDbContext(DbContextOptions<PharmaAppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            //builder.Entity<Medicine>().ToTable("Medicine");
            //builder.Entity<Category>().ToTable("Consultation");
            //builder.Entity<Supplier>().ToTable("Supplier");
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Prescription> Prescriptions { get; set; }

        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }

        public DbSet<Invoice> Invoices { get; set; }

        


    }
}
