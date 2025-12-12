using Labs10_11_12.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Labs10_11_12.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
    }
}
