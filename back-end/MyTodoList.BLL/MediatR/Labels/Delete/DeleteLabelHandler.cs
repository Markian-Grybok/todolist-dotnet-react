using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Labels.Delete;

public class DeleteLabelHandler : IRequestHandler<DeleteLabelCommand, Result<LabelDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public DeleteLabelHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<LabelDTO>> Handle(DeleteLabelCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                var labelEntity = await _repository.LabelRepository.GetFirstOrDefaultAsync(s => s.Id == request.LabelId);

                if (labelEntity == null)
                {
                    throw new NullReferenceException($"Label with ID {request.LabelId} not found");
                }

                _repository.LabelRepository.Delete(labelEntity);

                var resultIsSuccess = await _repository.SaveChangesAsync() > 0;

                if (!resultIsSuccess)
                {
                    return Result.Fail(new Error("Faild to delete label"));
                }

                var jabelDTO = _mapper.Map<LabelDTO>(labelEntity);

                transactionScope.Complete();
                return Result.Ok(jabelDTO);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
