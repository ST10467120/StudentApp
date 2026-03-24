using Microsoft.EntityFrameworkCore;
using SchoolApp.Models;


//Main class that interacts with the database. The bridge between code and the database tables.

namespace SchoolApp.Data
{
    public class SchoolAppContext : DbContext
    {
        public SchoolAppContext (DbContextOptions<SchoolAppContext> options)
            : base(options)
        {
        }

        public DbSet<SchoolApp.Models.Student> Student { get; set; } = default!;
        public DbSet<SchoolApp.Models.Module> Module { get; set; } = default!;
        public DbSet<SchoolApp.Models.ModuleSelection> ModuleSelection { get; set; } = default!;

    }
}
