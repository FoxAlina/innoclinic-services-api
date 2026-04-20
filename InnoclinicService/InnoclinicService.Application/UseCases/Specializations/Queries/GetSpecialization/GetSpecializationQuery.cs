using InnoclinicService.Application.UseCases.AuthAttributes;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Queries.GetSpecialization;

public record GetSpecializationQuery 
(
    Guid Id
): IRequest<BaseResponse<SpecializationDto>>;


