using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Domain.Model.Commands;
using u20211c221.Profile.Domain.Repositories;
using u20211c221.Profile.Domain.Services;
using u20211c221.Shared.Domain.Repositories;

namespace u20211c221.Profile.Application.Internal.CommandServices;

public class ProfileCommandService (IProfileRepository profileRepository, IUnitOfWork unitOfWork) : IProfileCommandService
{
    public async Task<Profiles?> Handle(CreateProfileCommand command)
    {
        var profile = new Profiles(command.UserId, command.Name, command.Role);
        await profileRepository.AddAsync(profile); 
        await unitOfWork.CompleteAsync();
        return profile;
    }

    public async Task<Profiles?> Handle(UpdateProfileCommand command)
    {
        var profile = await profileRepository.FindByIdAsync(command.Id);
        if (profile == null) return null;
        profile.Update(command.UserId, command.Name);
        profileRepository.Update(profile); 
        await unitOfWork.CompleteAsync();
        return profile;
    }

    public async Task<bool> Handle(DeleteProfileCommand command)
    {
        var profile = await profileRepository.FindByIdAsync(command.Id);
        if (profile == null) return false; 
        profileRepository.Remove(profile);
        await unitOfWork.CompleteAsync(); 
        return true;
    }
}