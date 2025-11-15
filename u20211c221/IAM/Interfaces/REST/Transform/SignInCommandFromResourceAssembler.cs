using u20211c221.IAM.Domain.Model.Commands;
using u20211c221.IAM.Interfaces.REST.Resources;

namespace u20211c221.IAM.Interfaces.REST.Transform;

public static class SignInCommandFromResourceAssembler
{
    public static SignInCommand ToCommandFromResource(SignInResource resource)
    {
        return new SignInCommand(resource.Username, resource.Password);
    }
}