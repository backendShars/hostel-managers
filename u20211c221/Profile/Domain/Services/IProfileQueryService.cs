using u20211c221.Profile.Domain.Model.Aggregates;
using u20211c221.Profile.Domain.Model.Queries;

namespace u20211c221.Profile.Domain.Services;

public interface IProfileQueryService
{
    Task<Profiles?> Handle(GetProfileByIdQuery query); 
    Task<IEnumerable<Profiles>> Handle(GetAllProfilesQuery query);
}