using InnoclinicService.Application.Interfaces.Repositories;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using InnoclinicService.Domain.Exceptions;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.EditSpecialization;

public class EditSpecializationCommandHandler : IRequestHandler<EditSpecializationCommand, BaseResponse<SpecializationDto>>
{
    protected readonly ISpecializationRepository _specializationRepository;

    public EditSpecializationCommandHandler(
        ISpecializationRepository specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    public async Task<BaseResponse<SpecializationDto>> Handle(EditSpecializationCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<SpecializationDto>();

        try
        {
            var doctorProfile = await _specializationRepository.GetByIdAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new SpecializationDoesNotExistException();

            doctorProfile.Name = request.SpecializationDto.Name;
            doctorProfile.Description = request.SpecializationDto.Description != null ? request.SpecializationDto.Description : doctorProfile.Description;

            _specializationRepository.Update(doctorProfile);
            await _specializationRepository.SaveAsync(cancellationToken);

            response.Data = new SpecializationDto(doctorProfile.Id,
                    doctorProfile.Name,
                    doctorProfile.Description);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Specialization was updated successfuly!";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
