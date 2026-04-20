using FluentValidation;
using InnoclinicService.Application.Behavior;
using InnoclinicService.Application.UseCases.Behavior;
using InnoclinicService.Application.UseCases.Specializations.Commands.CreateSpecialization;
using InnoclinicService.Application.UseCases.Specializations.Queries.GetSpecializationList;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicService.Infrastructure.Extensions;

public static class MediatRServiceCollectionExtension
{
    public static IServiceCollection AddMediatRComponents(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(GetSpecializationListQueryHandler)));
        serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateSpecializationCommandValidator));

        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));

        return serviceCollection;
    }
}
