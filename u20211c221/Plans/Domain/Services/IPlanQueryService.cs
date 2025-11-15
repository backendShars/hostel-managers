using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Domain.Model.Queries;

namespace u20211c221.Plans.Domain.Services;

public interface IPlanQueryService
{
    Task<Plan?> Handle(GetPlanByIdQuery query); 
    Task<IEnumerable<Plan>> Handle(GetAllPlansQuery query);
}