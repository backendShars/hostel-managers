using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Domain.Model.Queries;
using u20211c221.Profile.Domain.Repositories;
using u20211c221.Profile.Domain.Services;

namespace u20211c221.Profile.Application.Internal.QueryServices;

public class ProfileQueryService (IProfileRepository profileRepository) : IProfileQueryService
{
    public async Task<Profiles?> Handle(GetProfileByIdQuery query) =>  await profileRepository.FindByIdAsync(query.Id);
    
    public async Task<IEnumerable<Profiles>> Handle(GetAllProfilesQuery query) => await profileRepository.ListAsync();
    
}