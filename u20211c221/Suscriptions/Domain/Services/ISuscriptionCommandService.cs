using u20211c221.Suscriptions.Domain.Model.Aggregates;
using u20211c221.Suscriptions.Domain.Model.Commands;

namespace u20211c221.Suscriptions.Domain.Services;

public interface ISuscriptionCommandService
{
    Task<Suscription?> Handle(CreateSuscriptionCommand command);
    Task<Suscription?> Handle(UpdateSuscriptionCommand command);
    Task<bool> Handle(DeleteSuscriptionCommand command);
}