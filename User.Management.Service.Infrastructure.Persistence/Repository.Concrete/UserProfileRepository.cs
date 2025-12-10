using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User.Management.Service.Application.Repository.Contract;
using User.Management.Service.Domain;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.Infrastructure.Persistence.Repository.Concrete
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly UserDbContext _context;
        public UserProfileRepository(UserDbContext context)
        {
            _context = context;
        }
        public async Task InitialUpdateAsync(UserProfile user, CancellationToken ct)
        {
            try
            {
                await _context.Profiles.AddAsync(user);
                await _context.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {

            }
        }
        public async Task<UserProfile> GetAsync(Guid userId, CancellationToken ct)
        {
            try
            {
                var userProfile = await _context.Profiles
                    .Include(user => user.Address)
                    .AsNoTrackingWithIdentityResolution()
                    .FirstOrDefaultAsync(user => user.UserId == userId);
                if (userProfile == null)
                {
                    throw new KeyNotFoundException($"User with id '{userId}' not found.");
                }
                return userProfile;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
            finally
            {

            }
        }
        public async Task<UserProfile> UpdateAsync(Guid userId, UserProfile userProfile, CancellationToken ct)
        {
            try
            {
                if (userProfile == null)
                {
                    throw new ArgumentNullException(nameof(userProfile));
                }
                if (userProfile.UserId == userId)
                {
                    var isExist = await _context.Profiles.FirstOrDefaultAsync(user => user.UserId == userId);
                    if (isExist != null)
                    {
                        _context.Entry(userProfile).State = EntityState.Modified;
                        await _context.SaveChangesAsync(ct);
                        return await _context.Profiles.FirstOrDefaultAsync(user => user.UserId == userId);
                    }
                }
                throw new KeyNotFoundException($"User with id '{userId}' not found.");
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {

            }
        }
        public async Task DeleteAsync(Guid UserId, CancellationToken ct)
        {
            try
            {
                var isExist = await _context.Profiles.FirstOrDefaultAsync(user => user.UserId == UserId);
                if (isExist == null)
                {
                    throw new ArgumentNullException($"{nameof(UserId)} is not exist");
                }
                _context.Profiles.Remove(isExist);
                await _context.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
            finally
            {

            }
        }

       
    }
}
