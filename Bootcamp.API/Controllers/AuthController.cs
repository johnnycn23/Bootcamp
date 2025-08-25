using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;

namespace Bootcamp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IDataProtectionProvider dataProtectionProvider) : ControllerBase
    {
        private readonly IDataProtector _dataProtector = dataProtectionProvider.CreateProtector("AccessTokenProtector");

        [HttpGet("login")]
        public IActionResult Login()
        {
            // Triggers the OpenID Connect challenge, redirecting to Microsoft login
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = "/" // Redirect after successful login
            }, OpenIdConnectDefaults.AuthenticationScheme);
        }

        [HttpGet("/signout-callback-oidc")]
        public IActionResult SignoutCallback()
        {
            // Optional: Add custom logic here (e.g., show a message, redirect)
            return Ok(new { message = "You have been signed out." });
        }

        [HttpGet("access-token")]
        public IActionResult GetAccessToken()
        {
            var protectedToken = Request.Cookies["AccessToken"];
            if (string.IsNullOrEmpty(protectedToken))
                return Unauthorized("No access token cookie found.");

            try
            {
                var accessToken = _dataProtector.Unprotect(protectedToken);
                return Ok(new { accessToken });
            }
            catch
            {
                return BadRequest("Invalid or corrupted token.");
            }
        }
    }
}
