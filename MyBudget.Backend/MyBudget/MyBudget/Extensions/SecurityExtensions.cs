using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace MyBudget.Presentation.Extensions
{
    /// <summary>
    /// Extensions to configure application security, including cookie policies and HSTS
    /// </summary>
    public static class SecurityExtensions
    {
        /// <summary>
        ///  Adds custom security services, configuring cookie policies and HSTS
        /// </summary>
        public static IServiceCollection AddCustomSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.HttpOnly = HttpOnlyPolicy.Always;
                options.Secure = CookieSecurePolicy.Always;
                options.MinimumSameSitePolicy = SameSiteMode.Lax;
            });

            services.AddHsts(options =>
            {
                options.Preload = true;
                options.IncludeSubDomains = true;
                options.MaxAge = TimeSpan.FromDays(365);
            });

            services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            var key = configuration["Jwt:Key"]!;

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new()
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

                        ClockSkew = TimeSpan.Zero
                    };
                });

            services.AddAuthorization();

            return services;
        }

        /// <summary>
        /// Adds the custom security middleware to the application pipeline, enabling HSTS and cookie policies
        /// </summary>
        public static IApplicationBuilder UseCustomSecurity(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                var headers = context.Response.Headers;

                headers.Append("X-Content-Type-Options", "nosniff");
                headers.Append("X-Frame-Options", "DENY");
                headers.Append("Referrer-Policy", "no-referrer-when-downgrade");
                headers.Append("X-Permitted-Cross-Domain-Policies", "none");
                headers.Append("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
                headers.Append("Content-Security-Policy", "default-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'self';");

                await next();
            });

            app.UseCookiePolicy();
            app.UseHsts();

            return app;
        }
    }
}