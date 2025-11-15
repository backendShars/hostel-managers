using u20211c221.IAM.Domain.Model.Aggregates;
using u20211c221.IAM.Interfaces.REST.Resources;

namespace u20211c221.IAM.Interfaces.REST.Transform;

public static class UserResourceFromEntityAssembler
{
    public static UserResource ToResourceFromEntity(User user)
    {
        return new UserResource(user.Id, user.Username);
    }
}