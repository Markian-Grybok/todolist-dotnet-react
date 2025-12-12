using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;

namespace MyTodoList.BLL.MediatR.Labels.Create;

public record CreateLabelCommand(CreateLabelDTO NewLabel) : IRequest<Result<LabelDTO>>;
