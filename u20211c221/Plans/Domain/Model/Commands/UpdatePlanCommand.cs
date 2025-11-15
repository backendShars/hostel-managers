namespace u20211c221.Plans.Domain.Model.Commands;

public record UpdatePlanCommand(int Id, string Name, double Cost, string Description);