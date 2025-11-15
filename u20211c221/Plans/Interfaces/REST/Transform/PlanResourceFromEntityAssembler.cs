using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Interfaces.REST.Resources;

namespace u20211c221.Plans.Interfaces.REST.Transform;

public class PlanResourceFromEntityAssembler
{
    public static PlanResource ToResourceFromEnntity(Plan entity) =>
        new PlanResource(entity.Id, entity.Name, entity.Cost, entity.Description);
}