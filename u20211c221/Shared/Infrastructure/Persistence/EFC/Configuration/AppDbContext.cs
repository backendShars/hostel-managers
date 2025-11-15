using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using u20211c221.IAM.Domain.Model.Aggregates;
using u20211c221.IAM.Infrastructure.Persistence.EFC.Configuration.Extensions;
using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Infrastructure.Persistence.EFC.Configuration.Extensions;
using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Infrastructure.Persistence.EFC.Configuration.Extensions;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using u20211c221.Suscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace u20211c221.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
   /// <summary>
   ///     On configuring the database context
   /// </summary>
   /// <remarks>
   ///     This method is used to configure the database context.
   ///     It also adds the created and updated date interceptor to the database context.
   /// </remarks>
   /// <param name="builder">
   ///     The option builder for the database context
   /// </param>
   protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

   /// <summary>
   ///     On creating the database model
   /// </summary>
   /// <remarks>
   ///     This method is used to create the database model for the application.
   /// </remarks>
   /// <param name="builder">
   ///     The model builder for the database context
   /// </param>
   protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Suscriptions Context
        builder.ApplySuscriptionsConfigurations();
        
        // Plans Context
        builder.ApplyPlanConfigurations();
        
        // Relationships Plan - Suscriptions
        builder.Entity<Plan>()
            .HasMany(p => p.Suscriptions)
            .WithOne(s => s.Plan)
            .HasForeignKey(s => s.PlanId);
        
        // Relationships IAM - Profile
        builder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<Profiles>(p => p.UserId);

        builder.Entity<Profiles>()
            .HasIndex(p => p.UserId).IsUnique(); // Asegura 1:1 en BD
        
        // IAM Context
        builder.ApplyIamConfiguration();
        
        // Profile Context
        builder.ApplyProfileConfigurations();
        
        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}