using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Cryptography;

namespace Bootcamp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IConfiguration configuration) : ControllerBase
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly IConfidentialClientApplication _confidentialClientApp = ConfidentialClientApplicationBuilder
                .Create(configuration["AzureAd:ClientId"])
                .WithClientSecret(configuration["AzureAd:ClientSecret"])
                .WithAuthority(new Uri(configuration["AzureAd:Instance"] + configuration["AzureAd:TenantId"]))
                .WithRedirectUri(configuration["AzureAd:RedirectUri"])
                .Build();


        /// <summary>
        /// Generate login URL
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("login-url")]
        public IActionResult GetLoginUrl()
        {
            var tenantId = _configuration["AzureAd:TenantId"];
            var clientId = _configuration["AzureAd:ClientId"];
            var redirectUri = _configuration["AzureAd:RedirectUri"];

            // Generate a secure random state value
            var stateBytes = new byte[32];
            RandomNumberGenerator.Fill(stateBytes);
            var state = Convert.ToBase64String(stateBytes);

            // Utilize custom API scope
            var customScope = $"api://{clientId}/api.req";
            var scope = $"{customScope} openid profile offline_access";

            var url = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/authorize?" +
                      $"client_id={clientId}&" +
                      $"response_type=code&" +
                      $"redirect_uri={WebUtility.UrlEncode(redirectUri)}&" +
                      $"response_mode=query&" +
                      $"scope={WebUtility.UrlEncode(scope)}&" +
                      $"state={WebUtility.UrlEncode(state)}";

            return Ok(new { loginUrl = url });
        }

        /// <summary>
        /// Generate token by authorization code
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("get-token")]
        public async Task<IActionResult> ExchangeCodeForToken([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest(new { error = "Authorization code is required." });
            }

            // Utilize custom API scope
            var customScope = $"api://{_configuration["AzureAd:ClientId"]}/{_configuration["AzureAd:Scopes"]}";
            var result = await _confidentialClientApp
                .AcquireTokenByAuthorizationCode([customScope], code)
                .ExecuteAsync();

            // Parse the ID token to extract claims
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(result.IdToken);

            // Try to get the email from claims
            var email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email" || c.Type == "preferred_username")?.Value;

            return Ok(new
            {
                Email = email,
                AccessToken = result.AccessToken,
                ExpiresIn = (int)(result.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds,
                IdToken = result.IdToken
            });
        }

        /// <summary>
        /// Logout and redirect to post logout URL
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("get-logout-url")]
        public IActionResult GetLogoutUrl()
        {
            var clientId = _configuration["AzureAd:ClientId"];
            var postLogoutUri = _configuration["AzureAd:PostLogoutRedirectUri"];

            var logoutUrl = $"https://login.microsoftonline.com/common/oauth2/v2.0/logout?" +
                           $"post_logout_redirect_uri={WebUtility.UrlEncode(postLogoutUri)}&" +
                           $"client_id={clientId}";

            return Ok(new { logoutUrl });
        }

        /// <summary>
        /// Get token information
        /// </summary>
        /// <returns></returns>
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("token-info")]
        public IActionResult TokenInfo()
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
                return BadRequest("Invalid token format");

            var jwtToken = handler.ReadJwtToken(token);

            return Ok(new
            {
                Header = jwtToken.Header,
                Claims = jwtToken.Claims.Select(c => new { c.Type, c.Value }).ToList(),
                ValidTo = jwtToken.ValidTo
            });
        }
    }
}
