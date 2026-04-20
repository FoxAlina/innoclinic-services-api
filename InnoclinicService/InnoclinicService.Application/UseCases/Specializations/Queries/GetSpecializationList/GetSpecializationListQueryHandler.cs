using InnoclinicService.Application.Interfaces.Repositories;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using InnoclinicService.Domain.Exceptions;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Queries.GetSpecializationList;

public class GetSpecializationListQueryHandler : IRequestHandler<GetSpecializationListQuery, BaseResponse<List<SpecializationDto>>>
{
    protected readonly ISpecializationRepository _specializationRepository;

    public GetSpecializationListQueryHandler(
        ISpecializationRepository specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    public async Task<BaseResponse<List<SpecializationDto>>> Handle(GetSpecializationListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<SpecializationDto>>();

        try
        {
            var doctorProfileList = await _specializationRepository.GetAllAsync(cancellationToken);

            if (doctorProfileList == null)
            {
                throw new DomainException("Specializations were not found.");
            }

            List<SpecializationDto> profileDtoList;

            profileDtoList = doctorProfileList.Select(
                u => new SpecializationDto(u.Id,
                    u.Name,
                    u.Description))
                .ToList();

            response.Data = profileDtoList;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Specializations were found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }

}
