using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Columns.Delete;

public class DeleteColumnHandler : IRequestHandler<DeleteColumnCommand, Result<ColumnDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public DeleteColumnHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<Result<ColumnDTO>> Handle(DeleteColumnCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                var columnEntity = await _repository.ColumnRepository.GetFirstOrDefaultAsync(s => s.Id == request.ColumnId);

                if (columnEntity == null)
                {
                    throw new NullReferenceException($"Column with ID {request.ColumnId} not found");
                }

                _repository.ColumnRepository.Delete(columnEntity);

                var resultIsSuccess = await _repository.SaveChangesAsync() > 0;

                if (!resultIsSuccess)
                {
                    return Result.Fail(new Error("Faild to delete column"));
                }

                var columnDTO = _mapper.Map<ColumnDTO>(columnEntity);

                transactionScope.Complete();
                return Result.Ok(columnDTO);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
