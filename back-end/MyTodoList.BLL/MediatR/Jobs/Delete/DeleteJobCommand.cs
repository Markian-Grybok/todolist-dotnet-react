using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.MediatR.Jobs.Delete;

public record DeleteJobCommand(int JobId) : IRequest<Result<JobDTO>>;
