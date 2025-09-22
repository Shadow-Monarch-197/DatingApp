using DatingApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Data
{

    //public class DataContext : DbContext
    //{
    //    public DataContext(DbContextOptions options) : base(options)
    //    {
    //    }


    //}

    //below is primary constructor syntax
    public class DataContext(DbContextOptions options) : DbContext(options)
    {

        public DbSet<AppUser> Users { get; set; }
    }
}
