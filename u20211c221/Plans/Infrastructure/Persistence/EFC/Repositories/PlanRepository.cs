using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Domain.Repositories;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Configuration;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace u20211c221.Plans.Infrastructure.Persistence.EFC.Repositories;

public class PlanRepository(AppDbContext context) : BaseRepository<Plan>(context), IPlanRepository
{
    
}