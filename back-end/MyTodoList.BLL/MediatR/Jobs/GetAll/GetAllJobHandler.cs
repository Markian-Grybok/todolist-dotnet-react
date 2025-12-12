using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Jobs.GetAll;

public class GetAllJobHandler : IRequestHandler<GetAllJobQuery, Result<IEnumerable<JobDTO>>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public GetAllJobHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<JobDTO>>> Handle(GetAllJobQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var jobs = await _repository.JobRepository.GetAllAsync();

            if (jobs == null)
            {
                return Result.Fail(new Error("Cant getAll jobs"));
            }

            return Result.Ok(_mapper.Map<IEnumerable<JobDTO>>(jobs));
        }
        catch (Exception ex)
        {
            return Result.Fail(new Error(ex.Message));
        }
    }
}
