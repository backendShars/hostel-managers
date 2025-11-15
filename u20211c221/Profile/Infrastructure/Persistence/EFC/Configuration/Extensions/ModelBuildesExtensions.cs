using Microsoft.EntityFrameworkCore;
using u20211c221.Profile.Domain.Model.Aggregates;

namespace u20211c221.Profile.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuildesExtensions
{
    public static void ApplyProfileConfigurations(this ModelBuilder builder)
    {
        builder.Entity<Profiles>().HasKey(p => p.Id); 
        builder.Entity<Profiles>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Profiles>().Property(p => p.Name).IsRequired().HasMaxLength(60); 
        builder.Entity<Profiles>().Property(p => p.Role).IsRequired().HasMaxLength(16);
    }
}