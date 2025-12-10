using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Domain;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.Application.Repository.Contract
{
    public interface IUserProfileRepository
    {
        Task InitialUpdateAsync(UserProfile userProfile , CancellationToken ct);
        Task<UserProfile> GetAsync(Guid userId ,CancellationToken ct);
        Task<UserProfile> UpdateAsync(Guid id, UserProfile userProfile, CancellationToken ct);
        Task DeleteAsync(Guid userId,CancellationToken ct);
    }
}
