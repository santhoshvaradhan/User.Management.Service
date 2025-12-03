using Microsoft.EntityFrameworkCore;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.Infrastructure.Persistence
{
    public class UserDbContext : DbContext
    {
        public DbSet<UserProfile> Profiles { get; set; }
        public DbSet<Address> Address { get; set; }
        public UserDbContext(DbContextOptions<UserDbContext> dbContextOptions) : base(dbContextOptions)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserProfile>()
                        .HasOne(u => u.Address)
                        .WithOne(u => u.UserProfile)
                        .HasForeignKey<Address>(u => u.ProfileId);
        }
    }
}
