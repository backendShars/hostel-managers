using u20211c221.Suscriptions.Domain.Model.Aggregates;
using u20211c221.Suscriptions.Domain.Model.Queries;
using u20211c221.Suscriptions.Domain.Repositories;
using u20211c221.Suscriptions.Domain.Services;

namespace u20211c221.Suscriptions.Application.Internal.QueryServices;

public class SuscriptionQueryService (ISuscriptionRepository suscriptionRepository) : ISuscriptionQueryService
{
    public async Task<Suscription?> Handle(GetSuscriptionByIdQuery query) =>
        await suscriptionRepository.FindByIdAsync(query.Id);

    public async Task<IEnumerable<Suscription>> Handle(GetAllSuscriptionsQuery query) =>
        await suscriptionRepository.ListAsync(); 
}