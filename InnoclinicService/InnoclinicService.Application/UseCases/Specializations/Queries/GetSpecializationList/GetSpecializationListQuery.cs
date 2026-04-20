using InnoclinicService.Application.UseCases.AuthAttributes;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Queries.GetSpecializationList;

public record GetSpecializationListQuery : IRequest<BaseResponse<List<SpecializationDto>>>;


