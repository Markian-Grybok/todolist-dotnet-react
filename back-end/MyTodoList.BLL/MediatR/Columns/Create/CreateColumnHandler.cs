using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.DAL.Entities.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Columns.Create;

public class CreateColumnHandler : IRequestHandler<CreateColumnCommand, Result<ColumnDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public CreateColumnHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<ColumnDTO>> Handle(CreateColumnCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                if (request == null || request.NewColumn == null)
                {
                    throw new ArgumentException("Request or NewColumn is null");
                }

                var columnEntity = _mapper.Map<Column>(request.NewColumn);
                if (columnEntity == null)
                {
                    throw new ArgumentException("Failed to map CreateColumnDTO to Column entity");
                }

                columnEntity.CreatedAt = DateTime.UtcNow;

                var columns = await _repository.ColumnRepository.GetAllAsync();
                var maxPosition = columns.Any() ? columns.Max(c => c.Position) : -1;
                columnEntity.Position = maxPosition + 1;

                _repository.ColumnRepository.Create(columnEntity);

                await _repository.SaveChangesAsync();

                var resultDto = _mapper.Map<ColumnDTO>(columnEntity);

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
