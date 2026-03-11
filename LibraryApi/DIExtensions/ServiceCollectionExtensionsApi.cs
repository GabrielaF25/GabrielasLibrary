using LibraryApi.LibraryApiExceptionHandler;
using LibraryApi.Profiles;
using LibraryApi.Services;

namespace LibraryApi.DIExtensions;

public static class ServiceCollectionExtensionsApi
{
    public static IServiceCollection LibraryApiRegistrations(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(BookProfile).Assembly);
        services.AddScoped<ILibraryApiService, LibraryApiService>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        return services;
    }
}
