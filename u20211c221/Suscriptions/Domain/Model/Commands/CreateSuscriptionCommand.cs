namespace u20211c221.Suscriptions.Domain.Model.Commands;

public record CreateSuscriptionCommand(int PlanId, string NumberCard, string Date, string Cvv);