using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Columns.GetAll;

public class GetAllColumnHandler : IRequestHandler<GetAllColumnQuery, Result<IEnumerable<ColumnDTO>>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public GetAllColumnHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<ColumnDTO>>> Handle(GetAllColumnQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var columns = await _repository.ColumnRepository
                .GetAllAsync(
                    include: query => query
                        .Include(c => c.Jobs)
                            .ThenInclude(j => j.JobLabels)
                            .ThenInclude(jl => jl.Label!)
                );

            if (columns == null || !columns.Any())
            {
                return Result.Ok(Enumerable.Empty<ColumnDTO>());
            }

            return Result.Ok(_mapper.Map<IEnumerable<ColumnDTO>>(columns));
        }
        catch (Exception ex)
        {
            return Result.Fail<IEnumerable<ColumnDTO>>($"Error loading columns: {ex.Message}");
        }
    }
}
