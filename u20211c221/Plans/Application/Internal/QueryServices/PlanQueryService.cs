using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Domain.Model.Queries;
using u20211c221.Plans.Domain.Repositories;
using u20211c221.Plans.Domain.Services;

namespace u20211c221.Plans.Application.Internal.QueryServices;

public class PlanQueryService(IPlanRepository planRepository) : IPlanQueryService
{
    public async Task<Plan?> Handle(GetPlanByIdQuery query) =>
        await planRepository.FindByIdAsync(query.Id);

    public async Task<IEnumerable<Plan>> Handle(GetAllPlansQuery query) =>
        await planRepository.ListAsync();
}