using u20211c221.IAM.Domain.Model.Aggregates;

namespace u20211c221.Profile.Domain.Model.Commands;

public record UpdateProfileCommand(int Id, int UserId, string Name);