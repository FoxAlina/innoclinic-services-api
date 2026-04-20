using InnoclinicService.Application.Interfaces.Repositories;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using InnoclinicService.Domain.Entities;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.CreateSpecialization;

public class CreateSpecializationCommandHandler : IRequestHandler<CreateSpecializationCommand, BaseResponse<SpecializationDto>>
{
    protected readonly ISpecializationRepository _specializationRepository;

    public CreateSpecializationCommandHandler(
        ISpecializationRepository specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    public async Task<BaseResponse<SpecializationDto>> Handle(CreateSpecializationCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<SpecializationDto>();

        try
        {
            var specialization = new Specialization
            {
                Name = request.Name,
                Description = request.Description
            };

            _specializationRepository.Insert(specialization);
            await _specializationRepository.SaveAsync(cancellationToken);

            response.Data = new SpecializationDto(specialization.Id,
                    specialization.Name,
                    specialization.Description);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Specialization was created successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
