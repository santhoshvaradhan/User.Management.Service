using Microsoft.AspNetCore.Mvc;
using User.Management.Service.Application.DtoModels;
using User.Management.Service.Application.Service.Contract;
using User.Management.Service.Domain;
using User.Management.Service.Domain.Entities;

namespace User.Management.Service.WebApi.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;
        public UserProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        [HttpPost("initial-update-profile")]
        public async Task InitialUpdateProfile([FromBody] UserCommonDto user, CancellationToken ct)
        {
            try
            {
                await _userProfileService.InitialUpdateAsync(user, ct);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {

            }
        }

        [HttpPost("update-profile")]
        public async Task UpdateProfile(Guid id,[FromBody] UserProfile userProfile,CancellationToken ct)
        {
            try
            {
                 await _userProfileService.UpdateAsync(id, userProfile, ct);
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {

            }
        }
        [HttpGet("get-profile")]
        public async Task<UserProfile> GetProfile(Guid id,CancellationToken ct)
        {
            try
            {
                return await _userProfileService.GetAsync(id, ct);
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
