using u20211c221.IAM.Domain.Model.Commands;
using u20211c221.IAM.Interfaces.REST.Resources;

namespace u20211c221.IAM.Interfaces.REST.Transform;

public static class SignUpCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource)
    {
        return new SignUpCommand(resource.Username, resource.Password);
    }
}