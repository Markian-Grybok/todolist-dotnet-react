using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Jobs.GetById;

public class GetJobByIdHandler : IRequestHandler<GetJobByIdQuery, Result<JobDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public GetJobByIdHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<JobDTO>> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var job = await _repository.JobRepository.GetFirstOrDefaultAsync(c => c.Id == request.JobId);

            if (job == null)
            {
                return Result.Fail(new Error("Cant get job"));
            }

            return Result.Ok(_mapper.Map<JobDTO>(job));
        }
        catch (Exception e)
        {
            return Result.Fail(new Error(e.Message));
        }
    }
}
