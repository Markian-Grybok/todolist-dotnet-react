using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.MediatR.Jobs.Create;

public record CreateJobCommand(CreateJobDTO NewJob) : IRequest<Result<JobDTO>>;
