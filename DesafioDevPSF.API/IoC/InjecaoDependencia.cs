using DesafioDevPSF.Application.Interfaces;
using DesafioDevPSF.Application.Services;
using DesafioDevPSF.Domain.Interfaces;
using DesafioDevPSF.Infraestrutura.Database;
using DesafioDevPSF.Infraestrutura.Repository;

namespace DesafioDevPSF.API.IoC
{
    public static class InjecaoDependencia
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
        {
            services.AddScoped<IDividaService, DividaService>();
            services.AddScoped<IDividaRepository, DividaRepository>();
            services.AddSingleton<IDbDesafio, DbDesafio>();
            return services;
        }
    }
}
