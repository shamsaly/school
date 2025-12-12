using Microsoft.EntityFrameworkCore;
using School_S6.Model;

namespace School_S6.Data
{
    public class StoreDbCoontext:DbContext
    {


        public StoreDbCoontext(DbContextOptions<StoreDbCoontext>options):base(options)
        {
            
        }

        public DbSet<Teacher>    Teachers { get; set; }

        public DbSet<Student> Students { get; set; }
        public DbSet<Laptop> Laptops { get; set; }
        public DbSet<Subject> subjects { get; set; }
    }
}
