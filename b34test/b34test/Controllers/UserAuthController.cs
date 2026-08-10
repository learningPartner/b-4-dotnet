using Azure.Core;
using b34test.Interfaces;
using b34test.Model;
using b34test.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace b34test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthController : ControllerBase
    {

        public IUserService _IService;
        public TokenService _tokenSrv;

        public UserAuthController(IUserService context, TokenService tokenSrv)
        {
            _IService = context;
            _tokenSrv = tokenSrv;
        }


        [HttpPost("login")]
        public async Task<IActionResult> login(LogineModel obj)
        {
            try
            {
                var isExist = await _IService.login(obj);
                if (isExist != null)
                {

                    var token = _tokenSrv.GenerateToken(userId: isExist.UserId.ToString(), email: obj.Email, role: isExist.Role);
                    var refreshToken = await _tokenSrv.IssueRefreshTokenAsync(isExist);
                    return Ok(new
                    {
                        token,
                        refreshToken,
                        isExist
                    });
                }
                else
                {
                    return NotFound(new { message = "Invalid email or password" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestModel request)
        {
            var user = await _tokenSrv.GetUserByValidRefreshTokenAsync(request.RefreshToken);
            if (user == null)
                return Unauthorized(new { message = "Invalid or expired refresh token" });

            var newAccessToken = _tokenSrv.GenerateToken(userId: user.UserId.ToString(), email: user.Email, role: user.Role);
            var newRefreshToken = await _tokenSrv.IssueRefreshTokenAsync(user); // rotates & overwrites

            return Ok(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken,
                user
            });
        }

        [HttpPut("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(UpdatePasswordModel obj)
        {
            try
            {
                var isExist = await _IService.updatePassword(obj);
                if (isExist != null)
                {
                    return NoContent();
                }
                else
                {
                    return NotFound(new { message = "User Id is Wrong or Password Didn't Matched" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }
}
