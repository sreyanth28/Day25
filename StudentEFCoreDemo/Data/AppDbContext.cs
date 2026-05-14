//this will be used for saving connection string
//this will act as a bridge between the database and the application
//It is responsible for DB Communication
//It tracks entity changes

using Microsoft.EntityFrameworkCore;
using StudentEFCoreDemo.Models;

namespace StudentEFCoreDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        //above Property is used for accessing the student class members as properties
        public DbSet<Student> Students { get; set; }
    }
}