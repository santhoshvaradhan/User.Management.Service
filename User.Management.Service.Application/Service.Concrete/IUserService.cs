using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Application;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.Application.Service.Concrete
{
    public interface IUserService
    {
        Task FirstUpdateAsync();
        Task<UserProfile> GetAsync(Guid id,CancellationToken ct);
        Task UpdateAsync(UserProfile profile,CancellationToken ct);
    }
}
