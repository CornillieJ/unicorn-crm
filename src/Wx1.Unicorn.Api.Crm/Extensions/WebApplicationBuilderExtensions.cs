using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Helpers;

namespace Wx1.Unicorn.Api.Crm.Extensions;

public static class WebApplicationBuilderExtensions
{
    /// <summary>
    /// This method configures the usage of Identity and Jwt tokens
    /// The current setup has no validations so it is only for testing purposes
    /// </summary>
    /// <param name="builder"></param>
    /// <returns>The builder, to enable method chaining</returns>
    public static WebApplicationBuilder AddIdentityWithJwtConfiguration(
        this WebApplicationBuilder builder
    )
    {
        // Identity configuration
        builder
            .Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                //only for testing purposes!
                options.SignIn.RequireConfirmedEmail = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 5;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>();

        builder
            .Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(jwtOptions =>
            {
                jwtOptions.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateActor = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = builder.Configuration["JWTConfiguration:Issuer"],
                    ValidAudience = builder.Configuration["JWTConfiguration:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JWTConfiguration:SigningKey"])
                    ),
                };
            });
        return builder;
    }

    /// <summary>
    /// This method registers and configures Swagger services in the DI container
    /// including JWT authentication support and swagger documentation about our team.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns>The builder to enable method chaining</returns>
    public static WebApplicationBuilder AddSwaggerWithJwt(this WebApplicationBuilder builder)
    {
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "WorkPlace Experience 1 - Unicorn - Customer Relationship Management",
                    Version = "v1",
                    TermsOfService = null,
                    Contact = new OpenApiContact()
                    {
                        Name = "Jeffrey Cornillie",
                        Email = "jeffrey.cornillie@student.howest.be",
                        Url = new Uri("https://github.com/CornillieJ"),
                    },
                    Description = "API For WorkPlace Experience 1 - Team unicorn",
                }
            );
            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your token in the text input below.",
                }
            );
            options.AddSecurityRequirement(
                new OpenApiSecurityRequirement
                {
                    [
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer",
                            },
                        }
                    ] = new List<string>(),
                }
            );
        });

        return builder;
    }

    /// <summary>
    /// This method Adds sql server and uses the DefaultConnection set up in appsettings.json
    /// </summary>
    /// <param name="builder"></param>
    /// <returns>The builder to allow method chaining</returns>
    public static WebApplicationBuilder AddSqlServer(this WebApplicationBuilder builder)
    {
        string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sql => sql.MigrationsAssembly("Wx1.Unicorn.Api.Crm.Core")
            );
        });
        return builder;
    }

    /// <summary>
    /// Register services to the DI container
    /// </summary>
    /// <param name="builder"></param>
    /// <returns>The builder to allow method chaining</returns>
    public static WebApplicationBuilder AddEfServices(this WebApplicationBuilder builder)
    {
        ServiceRegistration.RegisterServices(builder.Services);
        return builder;
    }
}
