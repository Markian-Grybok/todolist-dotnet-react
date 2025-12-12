using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;

namespace MyTodoList.BLL.MediatR.Labels.GetById;

public record GetLabelByIdQuery(int LabelId) : IRequest<Result<LabelDTO>>;
