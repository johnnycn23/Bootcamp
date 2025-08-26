using Bootcamp.API.Middlewares;
using Bootcamp.Application;
using Bootcamp.Data.Contexts;
using Bootcamp.Data.Repositories;
using Bootcamp.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add CORS policy to allow UI to access the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUI", policy =>
    {
        policy.WithOrigins("https://localhost:7103") // UI url
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Must be enabled to allow cookies and authentication headers
    });
});

// Add authentication with explicit JWT Bearer scheme
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"),
        jwtBearerScheme: JwtBearerDefaults.AuthenticationScheme);

// Configure JWT validation options
builder.Services.Configure<JwtBearerOptions>(
    JwtBearerDefaults.AuthenticationScheme,
    options =>
    {
        // Allows detailed errors in development environment
        options.IncludeErrorDetails = true;

        // Validate the 'scope' claim in the token
        options.TokenValidationParameters.ValidIssuers =
        [
            $"https://login.microsoftonline.com/{builder.Configuration["AzureAd:TenantId"]}/v2.0"
        ];
    });

// Add authorization policy
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ValidateToken", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("scp", "api.req"); // Validate custom scope claim
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

// Add Swagger services
// Register the Swagger generator, defining 1 or more Swagger documents
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bootcamp API",
        Version = "v1",
        Description = "An API to perform Employee operations",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "Johnny Chu",
            Email = "johnnychu1023@outlook.com",
            Url = new Uri("https://twitter.com/jwalkner"),
        },
        License = new OpenApiLicense
        {
            Name = "Bootcamp API LICX",
            Url = new Uri("https://example.com/license"),
        }
    });

    // Add JWT Bearer security definition
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    // Add security requirement to use Bearer token globally
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Set the comments path for the Swagger JSON and UI.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();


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
}

// Register exception handler middleware
app.UseMiddleware<ExceptionHandlerMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bootcamp API V1");
    });
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCookiePolicy();
app.UseCors("AllowUI");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
