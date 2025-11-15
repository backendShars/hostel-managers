using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Domain.Repositories;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Configuration;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace u20211c221.Profile.Infrastructure.Persistence.EFC.Repositories;

public class ProfileRepository (AppDbContext context) : BaseRepository<Profiles>(context), IProfileRepository
{
    
}