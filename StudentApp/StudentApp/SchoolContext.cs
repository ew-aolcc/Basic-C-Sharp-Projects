using Microsoft.EntityFrameworkCore;

namespace StudentApp {
    // Setup session manager.
    public class SchoolContext : DbContext {
        // The collection of Student records.
        public DbSet<Student> Students { get; set; }

        // Configures the SQL Server connection.
        protected override void OnConfiguring(DbContextOptionsBuilder options) {
            options.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True"
            );
        }
    }
}