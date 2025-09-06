using Microsoft.EntityFrameworkCore;
using NetCoreAI.Project_Demo.Entities;

namespace NetCoreAI.Project_Demo.Context;

public class ApiContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
      "Server=localhost;Initial Catalog=ApiDb;Integrated Security=True;TrustServerCertificate=True"
  );
    }

   public DbSet<Customer> Customers { get; set; }

}
