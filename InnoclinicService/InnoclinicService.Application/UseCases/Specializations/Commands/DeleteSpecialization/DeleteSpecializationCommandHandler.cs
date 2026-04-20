using InnoclinicService.Application.Interfaces.Repositories;
using InnoclinicService.Application.UseCases.Common;
using InnoclinicService.Application.UseCases.Specializations.DTOs;
using InnoclinicService.Domain.Exceptions;
using MediatR;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.DeleteSpecialization;

public class DeleteSpecializationCommandHandler : IRequestHandler<DeleteSpecializationCommand, BaseResponse<SpecializationDto>>
{
    protected readonly ISpecializationRepository _specializationRepository;

    public DeleteSpecializationCommandHandler(ISpecializationRepository specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    public async Task<BaseResponse<SpecializationDto>> Handle(DeleteSpecializationCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<SpecializationDto>();

        try
        {
            var specialization = await _specializationRepository.GetByIdAsync(request.Id);

            if (specialization == null)
                throw new SpecializationDoesNotExistException();

            await _specializationRepository.DeleteAsync(request.Id);
            await _specializationRepository.SaveAsync(cancellationToken);

            specialization = await _specializationRepository.GetByIdAsync(request.Id);

            if (specialization is null)
            {
                response.Succcess = true;
                response.Message = "Specialization has been deleted successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
