using u20211c221.Suscriptions.Domain.Model.Aggregates;
using u20211c221.Suscriptions.Domain.Model.Queries;

namespace u20211c221.Suscriptions.Domain.Services;

public interface ISuscriptionQueryService
{
    Task<Suscription?> Handle(GetSuscriptionByIdQuery query);
    Task<IEnumerable<Suscription>> Handle(GetAllSuscriptionsQuery query);
}