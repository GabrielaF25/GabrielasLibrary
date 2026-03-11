using FluentValidation;
using GabrielasLibrary.Entities;
using GabrielasLibrary.Repositories;
using GabrielasLibrary.Services;
using GabrielasLibrary.ValidateEntities;
using Microsoft.Extensions.DependencyInjection;

namespace GabrielasLibrary.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection LibraryRegistrations (this IServiceCollection services)
    {
        services.AddScoped<ILibraryRepositories, LibraryRepositories>();
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<IValidator<Book>, ValidateBookClass>();

        return services;
    }
}
