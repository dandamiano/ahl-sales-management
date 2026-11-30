using Microsoft.EntityFrameworkCore;
using AHL.Sales.Api.Models;

namespace AHL.Sales.Api.Data
{
    public class SalesDbContext :  DbContext
    {
        public SalesDbContext(DbContextOptions<SalesDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Sale> Sales { get; set; }
    }
}
