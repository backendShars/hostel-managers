using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Interfaces.REST.Resources;

namespace u20211c221.Profile.Interfaces.REST.Transform;

public class ProfileResourceFromEntityAssembler
{
    public static ProfileResource ToResourceFromEntity(Profiles entity) =>
        new ProfileResource(entity.Id, entity.Name, entity.Role);
}