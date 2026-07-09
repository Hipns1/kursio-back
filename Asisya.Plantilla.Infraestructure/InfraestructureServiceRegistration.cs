using Asisya.Plantilla.Domain.Dto.Auth;
using Asisya.Plantilla.Domain.Dto.Masivapp;
using Asisya.Plantilla.Infraestructure.ExternalService;
using Asisya.Plantilla.Infraestructure.ExternalService.Anthropic;
using Asisya.Plantilla.Infraestructure.Interfaces.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Profiling;
using Asisya.Plantilla.Infraestructure.Persistence;
using Asisya.Plantilla.Infraestructure.Repository.Audit;
using Asisya.Plantilla.Infraestructure.Repository.Auth;
using Asisya.Plantilla.Infraestructure.Repository.Common;
using Asisya.Plantilla.Infraestructure.Repository.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Asisya.Plantilla.Infraestructure.Repository.Profiling;
using Asisya.Plantilla.Infraestructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Asisya.Plantilla.Infraestructure
{
    public static class InfraestructureServiceRegistration
    {
        public static void AddInfraestructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            #region Redis Cache
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration["Redis:ConnectionString"];
                options.InstanceName = configuration["Redis:InstanceName"];
            });
            services.AddScoped<ITokenCacheService, TokenCacheService>();
            #endregion

            #region External services
            services.Configure<AuthServiceSettings>(configuration.GetSection("ExternalServices:AuthService"));
            services.AddHttpClient<IAuthLADPService, AuthLADPService>();
            services.Configure<MassivAppServiceSettings>(configuration.GetSection("ExternalServices:MassivAppService"));
            services.AddHttpClient<IMasivappEmailSenderService, MasivappEmailSenderService>();
            #endregion

            #region Common
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion
            
            #region Audit
            services.AddScoped<ISessionAuditQueryRepository, SessionAuditQueryRepository>();
            #endregion

            #region Profiling
            services.AddScoped<IRoleModuleQueryRepository, RoleModuleQueryRepository>();
            services.AddScoped<IRoleQueryRepository, RoleQueryRepository>();
            #endregion

            #region Learning
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IStudentProgressRepository, StudentProgressRepository>();
            services.AddScoped<IContentRepository, ContentRepository>();
            services.AddScoped<IOnboardingRepository, OnboardingRepository>();
            services.Configure<AnthropicSettings>(configuration.GetSection("Anthropic"));
            services.AddHttpClient<IAnthropicService, AnthropicService>();
            services.AddHostedService<ContentSeeder>();
            services.AddHostedService<OnboardingSeeder>();
            #endregion
        }
    }
}
