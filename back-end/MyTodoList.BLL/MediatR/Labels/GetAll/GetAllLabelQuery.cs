using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;

namespace MyTodoList.BLL.MediatR.Labels.GetAll;

public record GetAllLabelQuery : IRequest<Result<IEnumerable<LabelDTO>>>;
