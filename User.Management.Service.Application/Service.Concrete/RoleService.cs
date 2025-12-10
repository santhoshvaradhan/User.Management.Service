using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Application.Repository.Contract;
using User.Management.Service.Application.Service.Contract;

namespace User.Management.Service.Application.Service.Concrete
{
    public class RoleService //: IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        public RoleService(IRoleRepository roleRepository) 
        {
            _roleRepository = roleRepository;
        }
        
       

    }
}
