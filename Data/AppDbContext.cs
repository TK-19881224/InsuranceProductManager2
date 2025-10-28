using InsuranceProductManager2.Models;
using Microsoft.EntityFrameworkCore;

namespace InsuranceProductManager2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<LifeInsurancePolicy> LifeInsurancePolicies { get; set; }
        public DbSet<PremiumCalculationResult> PremiumCalculationResults { get; set; }

        public DbSet<FireInsurancePolicy> FireInsurancePolicies { get; set; }
        public DbSet<FirePremiumCalculationResult> FirePremiumCalculationResults { get; set; }

        public DbSet<AutoInsurancePolicy> AutoInsurancePolicies { get; set; }
        public DbSet<AutoPremiumCalculationResult> AutoPremiumCalculationResults { get; set; } 
    }
}