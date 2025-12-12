using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.DAL.Entities.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Columns.Update;

public class UpdateColumnHandler : IRequestHandler<UpdateColumnCommand, Result<ColumnDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public UpdateColumnHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<ColumnDTO>> Handle(UpdateColumnCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                if (request == null || request.UpdatedColumn == null)
                {
                    throw new ArgumentException("Request or UpdatedColumn is null");
                }
                var column = await _repository.ColumnRepository.GetFirstOrDefaultAsync(c => c.Id == request.UpdatedColumn.Id);

                if (column == null)
                {
                    throw new NullReferenceException($"Column with ID {request.UpdatedColumn.Id} not found");
                }

                var columnToUpdate = _mapper.Map<Column>(request.UpdatedColumn);
                columnToUpdate.CreatedAt = column.CreatedAt;
                columnToUpdate.UpdatedAt = DateTime.UtcNow;
                if (request.UpdatedColumn.Position == null)
                {
                    columnToUpdate.Position = column.Position;
                }

                _repository.ColumnRepository.Update(columnToUpdate);
                await _repository.SaveChangesAsync();

                var resultDto = _mapper.Map<ColumnDTO>(columnToUpdate);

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
