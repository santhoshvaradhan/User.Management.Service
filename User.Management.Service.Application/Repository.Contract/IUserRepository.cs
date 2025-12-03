using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User.Management.Service.Application.Repository.Contract
{
    public interface IUserRepository
    {
        Task GetAsync(Guid id ,CancellationToken ct);
        Task UpdateAsync();
        Task DeleteAsync(Guid userId,CancellationToken ct);
        Task FirstUpdateAsync(CancellationToken ct);
    }
}
