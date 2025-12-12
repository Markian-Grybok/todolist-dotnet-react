using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Entities.Jobs;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Jobs.MoveJob;

public class MoveJobHandler : IRequestHandler<MoveJobCommand, Result<JobDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public MoveJobHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<JobDTO>> Handle(MoveJobCommand request, CancellationToken cancellationToken)
    {

        using (var transactionScope = _repository.BeginTransaction())
        {
            try
            {
                if (request?.MoveData == null)
                {
                    return Result.Fail<JobDTO>("Move data is null");
                }

                var moveData = request.MoveData;

                var jobToMove = await _repository.JobRepository
                    .GetFirstOrDefaultAsync(j => j.Id == moveData.JobId);

                if (jobToMove == null)
                {
                    return Result.Fail<JobDTO>($"Job with ID {moveData.JobId} not found");
                }

                var targetColumnExists = await _repository.ColumnRepository
                    .GetFirstOrDefaultAsync(c => c.Id == moveData.TargetColumnId);

                if (targetColumnExists == null)
                {
                    return Result.Fail<JobDTO>($"Target column with ID {moveData.TargetColumnId} not found");
                }

                var jobsInTargetColumn = await _repository.JobRepository
                    .GetAllAsync(j => j.ColumnId == moveData.TargetColumnId);

                var maxAllowedPosition = jobToMove.ColumnId == moveData.TargetColumnId
                    ? jobsInTargetColumn.Count() - 1
                    : jobsInTargetColumn.Count();

                if (moveData.TargetPosition > maxAllowedPosition)
                {
                    return Result.Fail<JobDTO>(
                        $"Invalid target position. Maximum allowed position is {maxAllowedPosition}"
                    );
                }

                var sourceColumnId = jobToMove.ColumnId;
                var sourcePosition = jobToMove.Position;

                var isMovingWithinSameColumn = sourceColumnId == moveData.TargetColumnId;

                if (isMovingWithinSameColumn)
                {
                    var reorderResult = await ReorderWithinSameColumn(
                        jobToMove,
                        sourcePosition,
                        moveData.TargetPosition
                    );

                    if (reorderResult.IsFailed)
                    {
                        return Result.Fail<JobDTO>(reorderResult.Errors);
                    }
                }
                else
                {
                    var moveResult = await MoveBetweenColumns(
                        jobToMove,
                        sourceColumnId,
                        sourcePosition,
                        moveData.TargetColumnId,
                        moveData.TargetPosition
                    );

                    if (moveResult.IsFailed)
                    {
                        return Result.Fail<JobDTO>(moveResult.Errors);
                    }
                }

                jobToMove.ColumnId = moveData.TargetColumnId;
                jobToMove.Position = moveData.TargetPosition;
                jobToMove.UpdatedAt = DateTime.UtcNow;

                _repository.JobRepository.Update(jobToMove);
                await _repository.SaveChangesAsync();

                var updatedJob = await _repository.JobRepository
                    .GetFirstOrDefaultAsync(
                        predicate: j => j.Id == jobToMove.Id,
                        include: query => query
                            .Include(j => j.JobLabels).ThenInclude(jl => jl.Label!)
                    );

                var resultDto = _mapper.Map<JobDTO>(updatedJob);

                transactionScope.Complete();
                return Result.Ok(resultDto);
            }
            catch (DbUpdateException ex)
            {
                return Result.Fail<JobDTO>(
                    $"Database error occurred while moving job: {ex.InnerException?.Message ?? ex.Message}"
                );
            }
            catch (Exception ex)
            {
                return Result.Fail<JobDTO>($"Unexpected error occurred while moving job: {ex.Message}");
            }
        }
    }

    private async Task<Result> ReorderWithinSameColumn(
        Job jobToMove,
        int fromPosition,
        int toPosition)
    {
        try
        {
            if (fromPosition == toPosition)
            {
                return Result.Ok();
            }

            var columnId = jobToMove.ColumnId;

            if (fromPosition < toPosition)
            {
                var jobsToShift = await _repository.JobRepository
                    .GetAllAsync(
                        predicate: j => j.ColumnId == columnId
                                     && j.Position > fromPosition
                                     && j.Position <= toPosition
                    );

                foreach (var job in jobsToShift)
                {
                    job.Position--;
                    job.UpdatedAt = DateTime.UtcNow;
                    _repository.JobRepository.Update(job);
                }
            }
            else
            {
                var jobsToShift = await _repository.JobRepository
                    .GetAllAsync(
                        predicate: j => j.ColumnId == columnId
                                     && j.Position >= toPosition
                                     && j.Position < fromPosition
                    );

                foreach (var job in jobsToShift)
                {
                    job.Position++;
                    job.UpdatedAt = DateTime.UtcNow;
                    _repository.JobRepository.Update(job);
                }
            }

            await _repository.SaveChangesAsync();
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error reordering jobs within column: {ex.Message}");
        }
    }

    private async Task<Result> MoveBetweenColumns(
        Job jobToMove,
        int sourceColumnId,
        int sourcePosition,
        int targetColumnId,
        int targetPosition)
    {
        try
        {
            var jobsInSourceColumn = await _repository.JobRepository
                .GetAllAsync(
                    predicate: j => j.ColumnId == sourceColumnId
                                 && j.Position > sourcePosition
                );

            foreach (var job in jobsInSourceColumn)
            {
                job.Position--;
                job.UpdatedAt = DateTime.UtcNow;
                _repository.JobRepository.Update(job);
            }

            var jobsInTargetColumn = await _repository.JobRepository
                .GetAllAsync(
                    predicate: j => j.ColumnId == targetColumnId
                                 && j.Position >= targetPosition
                );

            foreach (var job in jobsInTargetColumn)
            {
                job.Position++;
                job.UpdatedAt = DateTime.UtcNow;
                _repository.JobRepository.Update(job);
            }

            await _repository.SaveChangesAsync();
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Fail($"Error moving job between columns: {ex.Message}");
        }
    }
}