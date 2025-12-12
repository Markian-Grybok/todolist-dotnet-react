using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Entities.Jobs;
using MyTodoList.DAL.Entities.Labels;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Jobs.Update;

public class UpdateJobHandler : IRequestHandler<UpdateJobCommand, Result<JobDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public UpdateJobHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<JobDTO>> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
    {

        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                if (request == null || request.UpdatedJob == null)
                {
                    throw new ArgumentException("Request or UpdatedJob is null");
                }

                var existingJob = await _repository.JobRepository
                    .GetFirstOrDefaultAsync(j => j.Id == request.UpdatedJob.Id, include: f => f.Include(x => x.JobLabels));

                if (existingJob == null)
                {
                    return Result.Fail<JobDTO>($"Job with ID {request.UpdatedJob.Id} not found");
                }

                UpdateJobFields(existingJob, request.UpdatedJob);

                await UpdateLabels(existingJob, request.UpdatedJob.LabelIds);

                _repository.JobRepository.Update(existingJob);
                await _repository.SaveChangesAsync();

                var updatedJob = await _repository.JobRepository
                    .GetFirstOrDefaultAsync(
                        predicate: j => j.Id == existingJob.Id,
                        include: query => query
                            .Include(j => j.JobLabels).ThenInclude(jl => jl.Label!)
                    );

                var resultDto = _mapper.Map<JobDTO>(updatedJob);

                transactionScope.Complete();
                return Result.Ok(resultDto);
            }
            catch (Exception ex)
            {
                return Result.Fail<JobDTO>(new Error(ex.Message));
            }
        }
    }

    private void UpdateJobFields(Job existingJob, UpdateJobDTO dto)
    {
        existingJob.Title = dto.Title;
        existingJob.Description = dto.Description;
        existingJob.DueDate = dto.DueDate;
        existingJob.ColumnId = dto.ColumnId;

        if (dto.Position.HasValue)
        {
            existingJob.Position = dto.Position.Value;
        }

        existingJob.UpdatedAt = DateTime.UtcNow;
    }

    private async Task UpdateLabels(Job job, List<int>? labelIds)
    {
        var labelsToRemove = new List<JobLabel>();
        var labelsToAdd = new List<JobLabel>();

        if (labelIds == null || !labelIds.Any())
        {
            labelsToRemove = job.JobLabels.ToList();
        }
        else
        {
            labelsToRemove = job.JobLabels.Where(jl => !labelIds.Contains(jl.LabelId)).ToList();

            var existingLabelIds = job.JobLabels.Select(jl => jl.LabelId);
            var labelsToAddIds = labelIds.Except(existingLabelIds).ToList();

            if (labelsToAddIds.Any())
            {
                labelsToAdd = labelsToAddIds.Select(labelId => new JobLabel
                {
                    JobId = job.Id,
                    LabelId = labelId,
                })
                .ToList();
            }
        }

        _repository.JobLabelRepository.DeleteRange(labelsToRemove);
        await _repository.JobLabelRepository.CreateRangeAsync(labelsToAdd);
        await _repository.SaveChangesAsync();
    }
}