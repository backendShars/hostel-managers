using Microsoft.EntityFrameworkCore;
using u20211c221.Suscriptions.Domain.Model.Aggregates;

namespace u20211c221.Suscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuildesExtensions
{
    public static void ApplySuscriptionsConfigurations(this ModelBuilder builder)
    {
        builder.Entity<Suscription>().HasKey(s => s.Id); 
        builder.Entity<Suscription>().Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Suscription>().Property(s => s.PlanId).IsRequired(); 
        builder.Entity<Suscription>().Property(s => s.NumberCard).IsRequired().HasMaxLength(16);
        builder.Entity<Suscription>().Property(s => s.Date).IsRequired().HasMaxLength(5); 
        builder.Entity<Suscription>().Property(s => s.Cvv).IsRequired();
    }
}