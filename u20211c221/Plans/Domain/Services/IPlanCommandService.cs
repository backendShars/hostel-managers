using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Domain.Model.Commands;

namespace u20211c221.Plans.Domain.Services;

public interface IPlanCommandService
{
    Task<Plan?> Handle(CreatePlanCommand command); 
    Task<Plan?> Handle(UpdatePlanCommand command);
    Task<bool> Handle(DeletePlanCommand command);
}