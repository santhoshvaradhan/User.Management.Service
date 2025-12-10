using User.Management.Service.Application.DtoModels;
using User.Management.Service.Application.Repository.Contract;
using User.Management.Service.Application.Service.Contract;
using User.Management.Service.Domain;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.Application.Service.Concrete
{
    public class UserProfileService : IUserProfileService
    {
        private readonly IUserProfileRepository _userProfileRepository;
        public UserProfileService(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;
        }

        public async Task InitialUpdateAsync(UserCommonDto user, CancellationToken ct)
        {
            try
            {
                var userProfile = new UserProfile() { 
                    Id = Guid.NewGuid(),
                    UserId = user.UserId,
                    UserName = user.Name,
                    Email = user.Email,
                    PhoneNumber = user.MobileNumber,
                    CreatedAt = DateTime.UtcNow,
                    LastUpdatedAt = DateTime.UtcNow,
                };
                await _userProfileRepository.InitialUpdateAsync(userProfile,ct);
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
                return await _userProfileRepository.GetAsync(userId, ct);
            }
            catch (Exception ex)
            {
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
                return await _userProfileRepository.UpdateAsync(userId, userProfile, ct);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {

            }

        }
    }
}
