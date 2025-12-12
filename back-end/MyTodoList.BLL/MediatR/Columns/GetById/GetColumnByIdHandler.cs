using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Columns.GetById;

public class GetColumnByIdHandler : IRequestHandler<GetColumnByIdQuery, Result<ColumnDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public GetColumnByIdHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<ColumnDTO>> Handle(GetColumnByIdQuery request, CancellationToken cancellationToken)
    {
        var column = await _repository.ColumnRepository
            .GetFirstOrDefaultAsync(c => c.Id == request.ColumnId);

        if (column == null)
        {
            return Result.Fail(new Error($"Column with ID {request.ColumnId} not found"));
        }

        return Result.Ok(_mapper.Map<ColumnDTO>(column));
    }
}
