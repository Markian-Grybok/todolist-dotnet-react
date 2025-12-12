using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Entities.Jobs;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Jobs.Delete;

public class DeleteJobHandler : IRequestHandler<DeleteJobCommand, Result<JobDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public DeleteJobHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<JobDTO>> Handle(DeleteJobCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                if (request == null)
                {
                    throw new ArgumentException("Request is null");
                }

                var jobToDelete = await _repository.JobRepository
                    .GetFirstOrDefaultAsync(j => j.Id == request.JobId);

                if (jobToDelete == null)
                {
                    return Result.Fail<JobDTO>($"Job with ID {request.JobId} not found");
                }
                
                var jobDTO = _mapper.Map<JobDTO>(jobToDelete);

                _repository.JobRepository.Delete(jobToDelete);
                await _repository.SaveChangesAsync();

                await ReorderJobsAfterDeletion(jobToDelete);

                transactionScope.Complete();
                return Result.Ok(jobDTO);
            }
            catch (Exception ex)
            {
                return Result.Fail<JobDTO>($"Error deleting job: {ex.Message}");
            }
        }

    }

    private async Task ReorderJobsAfterDeletion(Job jobToDelete)
    {
        var jobsToReorder = await _repository.JobRepository
            .GetAllAsync(j => j.ColumnId == jobToDelete.ColumnId &&
            j.Position > jobToDelete.Position);

        if (!jobsToReorder.Any())
        {
            return;
        }

        var jobsToUpdate = jobsToReorder.Select(job =>
        {
           job.Position--;
           // job.UpdatedAt = DateTime.UtcNow;

           return job;
        }).ToList();

        _repository.JobRepository.UpdateRange(jobsToUpdate);
        await _repository.SaveChangesAsync();
    }
}