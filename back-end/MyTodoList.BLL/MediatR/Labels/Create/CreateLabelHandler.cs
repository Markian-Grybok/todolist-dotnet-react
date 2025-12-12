using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.BLL.DTO.Labels;
using MyTodoList.DAL.Entities.Jobs;
using MyTodoList.DAL.Entities.Labels;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Labels.Create;

public class CreateLabelHandler : IRequestHandler<CreateLabelCommand, Result<LabelDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public CreateLabelHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<LabelDTO>> Handle(CreateLabelCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                if (request == null || request.NewLabel == null)
                {
                    throw new ArgumentException("Request or NewLabel is null");
                }

                var labelEntity = _mapper.Map<Label>(request.NewLabel);
                if (labelEntity == null)
                {
                    throw new ArgumentException("Failed to map CreateLabelDTO to Job entity");
                }

                labelEntity.CreatedAt = DateTime.UtcNow;

                _repository.LabelRepository.Create(labelEntity);

                await _repository.SaveChangesAsync();

                var resultDto = _mapper.Map<LabelDTO>(labelEntity);

                transactionScope.Complete();
                return Result.Ok(resultDto);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
