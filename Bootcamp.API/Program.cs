using Bootcamp.API.Middlewares;
using Bootcamp.Application;
using Bootcamp.Data.Contexts;
using Bootcamp.Data.Repositories;
using Bootcamp.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDataProtection();

// Add CORS policy to allow Swagger UI to access the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSwagger", policy =>
    {
        policy.WithOrigins("https://localhost:7239") // Swagger UI url
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Must be enabled to allow cookies and authentication headers
    });
});

// Add Azure AD authentication
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .EnableTokenAcquisitionToCallDownstreamApi()
    .AddInMemoryTokenCaches();

builder.Services.AddAuthentication("Bearer")
      .AddJwtBearer("Bearer", options =>
      {
          var instance = builder.Configuration["AzureAd:Instance"];
          var tenantId = builder.Configuration["AzureAd:TenantId"];
          var clientId = builder.Configuration["AzureAd:ClientId"];

          options.Authority = $"{instance}{tenantId}/v2.0";
          options.Audience = clientId;
      });

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri($"https://login.microsoftonline.com/{builder.Configuration["AzureAd:TenantId"]}/oauth2/v2.0/authorize"),
                TokenUrl = new Uri($"https://login.microsoftonline.com/{builder.Configuration["AzureAd:TenantId"]}/oauth2/v2.0/token"),
                Scopes = new Dictionary<string, string>
                {
                    { "openid", "OpenID" },
                    { "profile", "User Profile" }
                }
            }
        }
    });
});

builder.Services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    options.Events.OnTokenValidated = async context =>
    {
        // Get the access token from the authentication result
        var accessToken = context.SecurityToken.RawData;

        // Get the data protector
        var dataProtector = context.HttpContext.RequestServices
            .GetRequiredService<IDataProtectionProvider>()
            .CreateProtector("AccessTokenProtector");

        var protectedToken = dataProtector.Protect(accessToken);

        context.Response.Cookies.Append(
            "AccessToken",
            protectedToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            });

        // Build the redirect URL to a blank page with the access token as a query parameter
        var redirectUrl = "https://localhost:7239/";

        // Redirect the user to the blank page
        context.Response.Redirect(redirectUrl);

        // Mark the response as handled
        context.HandleResponse();
        await Task.CompletedTask;
    };
});

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<ApplicationAssemblyMarker>());

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddDbContext<BootcampWriteContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerWrite")));

builder.Services.AddDbContext<BootcampReadContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerRead")));

var app = builder.Build();

// Register exception handler middleware
app.UseMiddleware<ExceptionHandlerMiddleware>();

// Configure the HTTP request pipeline.  
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCookiePolicy();
app.UseCors("AllowSwagger");

app.UseMiddleware<AccessTokenMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
