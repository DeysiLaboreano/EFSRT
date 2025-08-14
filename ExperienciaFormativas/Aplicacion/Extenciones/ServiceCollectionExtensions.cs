
using AutoMapper;
using ExperienciaFormativas.Aplicacion.Mapeos;

namespace ExperienciaFormativas.Aplicacion.Extenciones
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationMappings(this IServiceCollection services)
        {
            // Configuración explícita de AutoMapper
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.AddProfile(new DocenteAppProfile()); // Usar tu nuevo perfil aquí
                                                            // Agregar otros perfiles aquí si los tienes
                config.AddProfile(new EstudianteAppProfile());

                config.AddProfile(new EmpresaAppProfile());

                config.AddProfile(new EFSRTAppProfile());
            });

            // Validar el mapeo al iniciar
            mapperConfig.AssertConfigurationIsValid();

            // Registrar IMapper como singleton
            services.AddSingleton(mapperConfig.CreateMapper());

            return services;
        }
    }
}


