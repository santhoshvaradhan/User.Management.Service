using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User.Management.Service.Domain.Entities
{
    public class Address
    {
        public Guid id {  get; set; }
        public Guid ProfileId { get; set; }
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int PostalCode { get; set; }
        public UserProfile? UserProfile { get; set; }
    }
}
