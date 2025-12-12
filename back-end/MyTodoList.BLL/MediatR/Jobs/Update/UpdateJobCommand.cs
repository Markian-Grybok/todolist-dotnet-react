using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.MediatR.Jobs.Update;

public record UpdateJobCommand(UpdateJobDTO UpdatedJob) : IRequest<Result<JobDTO>>;
