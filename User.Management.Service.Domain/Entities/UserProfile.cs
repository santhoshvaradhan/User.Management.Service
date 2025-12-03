using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace User.Management.Service.Domain.Entities
{
    public class UserProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public long MobileNumber {  get; set; }
        public byte[]? UserProfileImage { get; set; }
        public Address? Address { get; set; }

    }
}
