using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;

namespace MyTodoList.BLL.MediatR.Labels.Delete;

public record DeleteLabelCommand(int LabelId) : IRequest<Result<LabelDTO>>;
