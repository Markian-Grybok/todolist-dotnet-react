using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Entities.Jobs;
using MyTodoList.DAL.Entities.Labels;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Jobs.Create;

public class CreateJobHandler : IRequestHandler<CreateJobCommand, Result<JobDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public CreateJobHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<JobDTO>> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                var jobEntity = _mapper.Map<Job>(request.NewJob);

                jobEntity.CreatedAt = DateTime.UtcNow;

                var jobsInColumn = await _repository.JobRepository
                    .GetAllAsync(predicate: j => j.ColumnId == request.NewJob.ColumnId);

                jobEntity.Position = jobsInColumn.Any()
                    ? jobsInColumn.Max(j => j.Position) + 1
                    : 0;

                _repository.JobRepository.Create(jobEntity);
                await _repository.SaveChangesAsync();

                await AddLabels(jobEntity, request.NewJob.LabelIds);

                var createdJob = await _repository.JobRepository
                    .GetFirstOrDefaultAsync(
                        predicate: j => j.Id == jobEntity.Id);

                if (createdJob == null)
                {
                    return Result.Fail<JobDTO>("Не вдалося отримати створене завдання");
                }

                var resultDto = _mapper.Map<JobDTO>(createdJob);

                transactionScope.Complete();
                return Result.Ok(resultDto);
            }
            catch (Exception ex)
            {
                return Result.Fail<JobDTO>(ex.Message);
            }
        }
    }

    private async Task AddLabels(Job job, IEnumerable<int>? labelIds)
    {
        if (labelIds != null && labelIds.Any())
        {
            var validLabels = await _repository.LabelRepository
                .GetAllAsync(l => labelIds.Contains(l.Id));

            var joblabels = validLabels.Select(label => new JobLabel
            {
                JobId = job.Id,
                LabelId = label.Id
            })
            .ToList();

            await _repository.JobLabelRepository.CreateRangeAsync(joblabels);
            await _repository.SaveChangesAsync();
        }
    }
}