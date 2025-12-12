using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Jobs;

namespace MyTodoList.BLL.MediatR.Jobs.GetAll;

public class GetAllJobQuery : IRequest<Result<IEnumerable<JobDTO>>>;
