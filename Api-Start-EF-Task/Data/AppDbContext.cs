using Api_Start_EF_Task.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Start_EF_Task.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Book> Books { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }  
    }
}
