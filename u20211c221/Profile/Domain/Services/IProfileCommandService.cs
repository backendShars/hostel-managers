using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Domain.Model.Commands;

namespace u20211c221.Profile.Domain.Services;

public interface IProfileCommandService
{
    Task<Profiles?> Handle(CreateProfileCommand command); 
    Task<Profiles?> Handle(UpdateProfileCommand command);
    Task<bool> Handle(DeleteProfileCommand command);
}