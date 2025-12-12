using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.MediatR.Jobs.MoveJob;

public record MoveJobCommand(MoveJobDTO MoveData) : IRequest<Result<JobDTO>>;
