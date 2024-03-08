using Microsoft.AspNetCore.Identity;
using ReconDevTrack.Core.Repositories;
using ReconDevTrack.Data;

namespace ReconDevTrack.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ReconDevTrackDbContext _context;

        public RoleRepository(ReconDevTrackDbContext context)
        {
            _context = context;
        }

        public ICollection<IdentityRole> GetRoles()
        {
            return _context.Roles.ToList();
        }
    }
}
