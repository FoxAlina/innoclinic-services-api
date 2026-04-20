using InnoclinicService.Application.UseCases.AuthAttributes;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.EditSpecialization;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
public record EditSpecializationCommand : IRequest<BaseResponse<SpecializationDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required EditSpecializationDto SpecializationDto { get; init; }
}
