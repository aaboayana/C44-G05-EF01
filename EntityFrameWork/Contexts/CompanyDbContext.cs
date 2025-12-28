using EntityFrameWork.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameWork.Contexts;

public class CompanyDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=ProjectCompany;User Id=SA;Password=Mohamed.faisal8114;TrustServerCertificate=True;");
    }

    public DbSet<Employee> Employees { get; set; }
}