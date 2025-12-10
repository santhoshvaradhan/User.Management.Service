using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User.Management.Service.Domain;
    public class Role
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<UserEntity> Users { get; set; }
        public Role(Guid id, string name)
        {
            (Id,Name) = (id,name);
        }
        public Role()
        {
            
        }
    }

