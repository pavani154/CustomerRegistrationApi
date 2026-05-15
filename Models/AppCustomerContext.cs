using Microsoft.EntityFrameworkCore;

namespace CustomerRegistrationApi.Models
{
    public class AppCustomerContext : DbContext
    {
        public AppCustomerContext(DbContextOptions<AppCustomerContext> options) : base(options) { }

        public DbSet<CustomerInfo> Customers { get; set; }   
    }
}
