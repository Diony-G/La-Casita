using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PensionSystem.Persistence.context;

public class PensionSystemDbContextFactory : IDesignTimeDbContextFactory<PensionSystemDbContext>
{
    public PensionSystemDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PensionSystemDbContext>();
        optionsBuilder.UseSqlServer("Server=localhost;Database=PensionSystemDb;Trusted_Connection=True;TrustServerCertificate=True;");

        return new PensionSystemDbContext(optionsBuilder.Options);
    }
}