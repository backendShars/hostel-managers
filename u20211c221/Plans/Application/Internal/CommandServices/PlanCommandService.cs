using u20211c221.Plans.Domain.Model.Aggregates;
using u20211c221.Plans.Domain.Model.Commands;
using u20211c221.Plans.Domain.Repositories;
using u20211c221.Plans.Domain.Services;
using u20211c221.Shared.Domain.Repositories;

namespace u20211c221.Plans.Application.Internal.CommandServices;

public class PlanCommandService (IPlanRepository planRepository, IUnitOfWork unitOfWork) : IPlanCommandService
{
    public async Task<Plan?> Handle(CreatePlanCommand command)
    {
        var plan = new Plan(command.Name, command.Cost, command.Description);
        await planRepository.AddAsync(plan);
        await unitOfWork.CompleteAsync();
        return plan; 
    }

    public async Task<Plan?> Handle(UpdatePlanCommand command)
    {
        var plan = await planRepository.FindByIdAsync(command.Id);
        if (plan == null) return null; 
        plan.Update(command.Name, command.Cost, command.Description);
        planRepository.Update(plan); 
        await unitOfWork.CompleteAsync();
        return plan;
    }

    public async Task<bool> Handle(DeletePlanCommand command)
    {
        var plan = await planRepository.FindByIdAsync(command.Id); 
        if (plan == null) return false;
        planRepository.Remove(plan); 
        await unitOfWork.CompleteAsync();
        return true;
    }
}