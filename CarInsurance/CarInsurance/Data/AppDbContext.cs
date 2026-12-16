using Microsoft.EntityFrameworkCore;
using CarInsurance.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CarInsurance.Models.Insuree> Insuree { get; set; } = default!;
}
