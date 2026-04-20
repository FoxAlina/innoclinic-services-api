using InnoclinicService.Application.UseCases.AuthAttributes;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.DeleteSpecialization;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record DeleteSpecializationCommand : IRequest<BaseResponse<SpecializationDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
} 
