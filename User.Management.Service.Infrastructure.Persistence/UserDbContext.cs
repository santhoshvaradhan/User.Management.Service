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
            modelBuilder.Entity<UserProfile>(b =>
            {
                b.ToTable("Profiles");
                b.HasKey(x => x.Id);
                b.Property(x=>x.UserId).IsRequired();
                b.Property(x=>x.UserName).IsRequired().HasMaxLength(128);
                b.Property(x=> x.Email).IsRequired().HasMaxLength(256);
                b.Property(x=>x.IsActive).IsRequired().HasDefaultValue(true);
                b.Property(x=>x.CreatedAt).IsRequired();
                b.HasIndex(x => x.Id).IsUnique();
                b.HasIndex(x=>x.UserName).IsUnique();
                b.HasIndex(x=>x.Email).IsUnique();
            });
            modelBuilder.Entity<UserProfile>()
                        .HasOne(u => u.Address)
                        .WithOne(u => u.UserProfile)
                        .HasForeignKey<Address>(u => u.ProfileId);

            modelBuilder.Entity<Address>(b =>
            {
                b.ToTable("Address");
                b.HasKey(x => x.id);
            });
        }
    }
}
