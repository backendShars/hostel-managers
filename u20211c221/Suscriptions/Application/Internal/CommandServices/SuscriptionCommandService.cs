using u20211c221.Shared.Domain.Repositories;
using u20211c221.Suscriptions.Domain.Model.Aggregates;
using u20211c221.Suscriptions.Domain.Model.Commands;
using u20211c221.Suscriptions.Domain.Repositories;
using u20211c221.Suscriptions.Domain.Services;

namespace u20211c221.Suscriptions.Application.Internal.CommandServices;

public class SuscriptionCommandService(ISuscriptionRepository suscriptionRepository, IUnitOfWork unitOfWork)
    : ISuscriptionCommandService
{
    public async Task<Suscription?> Handle(CreateSuscriptionCommand command)
    {
        var suscription = new Suscription(command.PlanId, command.NumberCard, command.Date, command.Cvv);
        await suscriptionRepository.AddAsync(suscription);
        await unitOfWork.CompleteAsync(); 
        return suscription;
    }

    public async Task<Suscription?> Handle(UpdateSuscriptionCommand command)
    {
        var suscription = await suscriptionRepository.FindByIdAsync(command.Id);
        if (suscription == null) return null; 
        suscription.Update(command.PlanId, command.NumberCard, command.Date, command.Cvv);
        suscriptionRepository.Update(suscription);
        await unitOfWork.CompleteAsync();
        return suscription;
    }
    
    public async Task<bool> Handle(DeleteSuscriptionCommand command)
    {
        var suscription = await suscriptionRepository.FindByIdAsync(command.Id);
        if (suscription == null) return false; 
        suscriptionRepository.Remove(suscription);
        await unitOfWork.CompleteAsync(); 
        return true;
    }
}