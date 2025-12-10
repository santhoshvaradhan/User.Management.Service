using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Domain;

namespace User.Management.Service.Application.Repository.Contract
{
    public interface IRoleRepository
    {
        Task<bool> AssignRoleToUserAsync(Guid Userid ,string RoleName,CancellationToken ct);
        Task<bool> RemveRoleFromUserAsync(string Userid ,string RoleName,CancellationToken ct);
        Task<UserEntity> GetUserRolesAsync(Guid Userid,CancellationToken ct);
        Task<bool> LockAsync(Guid Userid,CancellationToken ct);
        Task<bool> UnlockAsync(Guid Userid,CancellationToken ct);
        Task<IEnumerable<UserEntity>> GetAllUsersAsync(CancellationToken ct);
    }
}
