using System.Threading;
using System.Threading.Tasks;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Role;

namespace Phoenix.Data.Repositories
{
    public interface IRoleRepository : IRepository<Role>
    {
        public List<GetRole> GetALLRole();
        Task AddAsync(Role role, CancellationToken cancellationToken);
    }
}