
using ReconDevTrack.Areas.Identity.Data;

namespace ReconDevTrack.Core.Repositories
{
    public interface IUserRepository
    {
        ICollection<ReconDevTrackUser> GetUsers();

        ReconDevTrackUser GetUser(string id);

        ReconDevTrackUser UpdateUser(ReconDevTrackUser user);
    }
}
