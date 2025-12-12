using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.MediatR.Jobs.GetById;

public record GetJobByIdQuery(int JobId) : IRequest<Result<JobDTO>>;
