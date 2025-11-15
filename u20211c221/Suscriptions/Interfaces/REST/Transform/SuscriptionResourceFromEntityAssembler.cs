using u20211c221.Suscriptions.Domain.Model.Aggregates;
using u20211c221.Suscriptions.Interfaces.REST.Resources;

namespace u20211c221.Suscriptions.Interfaces.REST.Transform;

public class SuscriptionResourceFromEntityAssembler
{
    public static SuscriptionResource ToResourceFromEntity(Suscription entity) =>
        new SuscriptionResource(entity.Id, entity.PlanId, entity.NumberCard, entity.Date, entity.Cvv); 
}