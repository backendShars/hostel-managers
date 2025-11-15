using u20211c221.Shared.Infrastructure.Persistence.EFC.Configuration;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Repositories;
using u20211c221.Suscriptions.Domain.Model.Aggregates;
using u20211c221.Suscriptions.Domain.Repositories;

namespace u20211c221.Suscriptions.Infrastructure.Persistence.EFC.Repositories;

public class SuscriptionRepository(AppDbContext context) : BaseRepository<Suscription>(context), ISuscriptionRepository
{
    
}