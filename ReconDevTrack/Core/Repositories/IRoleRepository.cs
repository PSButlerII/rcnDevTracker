using Microsoft.AspNetCore.Identity;

namespace ReconDevTrack.Core.Repositories
{
    public interface IRoleRepository
    {
        ICollection<IdentityRole> GetRoles();
    }
}
