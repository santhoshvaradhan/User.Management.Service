using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Application.DtoModels;
using User.Management.Service.Domain;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.Application.Service.Contract
{
    public interface IUserProfileService
    {
        Task InitialUpdateAsync(UserCommonDto user,CancellationToken ct);
        Task<UserProfile> GetAsync(Guid id,CancellationToken ct);
        Task<UserProfile> UpdateAsync(Guid id,UserProfile profile,CancellationToken ct);
    }
}
