using InnoclinicService.Application.Interfaces.Repositories;
using InnoclinicService.Persistence.Respositories;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicService.Persistence.Extensions;

public static class RepositoriesServiceCollectionExtension
{
    public static IServiceCollection AddRepositories(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<ISpecializationRepository, SpecializationRepository>();
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<IUserRoleRepository, UserRoleRepository>();

        return serviceCollection;
    }
}
