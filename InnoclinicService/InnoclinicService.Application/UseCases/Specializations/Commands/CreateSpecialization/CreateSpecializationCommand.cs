using InnoclinicService.Application.UseCases.AuthAttributes;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.CreateSpecialization;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
public record CreateSpecializationCommand
(
    string Name,
    string Description
) : IRequest<BaseResponse<SpecializationDto>>;
