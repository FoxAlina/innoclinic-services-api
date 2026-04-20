using InnoclinicService.Application.Interfaces.Repositories;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using InnoclinicService.Domain.Exceptions;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Queries.GetSpecialization;

public class GetSpecializationQueryHandler : IRequestHandler<GetSpecializationQuery, BaseResponse<SpecializationDto>>
{
    protected readonly ISpecializationRepository _specializationRepository;

    public GetSpecializationQueryHandler(
        ISpecializationRepository specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    public async Task<BaseResponse<SpecializationDto>> Handle(GetSpecializationQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<SpecializationDto>();

        try
        {
            var doctorProfile = await _specializationRepository.GetByIdAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new SpecializationDoesNotExistException();

            response.Data = new SpecializationDto(doctorProfile.Id,
                    doctorProfile.Name,
                    doctorProfile.Description);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Specialization was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
