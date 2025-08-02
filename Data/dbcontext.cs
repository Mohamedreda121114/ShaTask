using Microsoft.EntityFrameworkCore;
using ShaTask.Models;



namespace app.Data
{




    public class dbcontext : DbContext
    {


        public dbcontext(DbContextOptions<dbcontext> options) : base(options)
        {
        }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Branch>().ToTable("Branchs");
            modelBuilder.Entity<Cashier>().ToTable("Cashiers");
            modelBuilder.Entity<City>().ToTable("Citys");
            modelBuilder.Entity<InvoiceDetail>().ToTable("InvoiceDetails");
            modelBuilder.Entity<InvoiceHeader>().ToTable("InvoiceHeaders");

        }
    }
    
}
    
