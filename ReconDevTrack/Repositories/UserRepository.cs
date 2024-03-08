using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Core.Repositories;
using ReconDevTrack.Data;

namespace ReconDevTrack.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ReconDevTrackDbContext _context;

        public UserRepository(ReconDevTrackDbContext context)
        {
            _context = context;
        }

        public ICollection<ReconDevTrackUser> GetUsers()
        {
            return _context.Users.ToList();
        }

        public ReconDevTrackUser GetUser(string id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        public ReconDevTrackUser UpdateUser(ReconDevTrackUser user)
        {
            _context.Update(user);
            _context.SaveChanges();

            return user;
        }
    }
}
