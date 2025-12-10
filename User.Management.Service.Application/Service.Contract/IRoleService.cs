using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Domain;

namespace User.Management.Service.Application.Service.Contract
{
    public interface IRoleService
    {
        Task<bool> AssignRoleToUserAsync(Guid Userid, string RoleName, CancellationToken ct);
        Task<bool> RemveRoleFromUserAsync(string Userid, string RoleName, CancellationToken ct);
        Task<UserEntity> GetUserRolesAsync(Guid Userid, CancellationToken ct);
        Task<bool> LockAsync(Guid Userid, CancellationToken ct);
        Task<bool> UnlockAsync(Guid Userid, CancellationToken ct);
        Task<IEnumerable<UserEntity>> GetAllUsersAsync(CancellationToken ct);
    }
}
