using u20211c221.IAM.Domain.Model.Aggregates;
using u20211c221.IAM.Interfaces.REST.Resources;

namespace u20211c221.IAM.Interfaces.REST.Transform;

public static class AuthenticatedUserResourceFromEntityAssembler
{
    public static AuthenticatedUserResource ToResourceFromEntity(
        User user, string token)
    {
        return new AuthenticatedUserResource(user.Id, user.Username, token);
    }
}