using Microsoft.EntityFrameworkCore;
using u20211c221.Plans.Domain.Model.Aggregates;

namespace u20211c221.Plans.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuildesExtensions
{
    public static void ApplyPlanConfigurations(this ModelBuilder builder)
    {
        builder.Entity<Plan>().HasKey(p => p.Id); 
        builder.Entity<Plan>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Plan>().Property(p => p.Name).IsRequired().HasMaxLength(30);
        builder.Entity<Plan>().Property(p => p.Cost).IsRequired();
        builder.Entity<Plan>().Property(p => p.Description).IsRequired().HasMaxLength(500);
    }
}