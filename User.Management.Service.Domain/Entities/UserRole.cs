using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User.Management.Service.Domain
{
    public class UserRole
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        // Navigations
        public UserEntity User { get; set; } = default!;
        public Role Role { get; set; } = default!;

    }
}
