namespace u20211c221.Plans.Domain.Model.Commands;

public record CreatePlanCommand(string Name, double Cost, string Description);