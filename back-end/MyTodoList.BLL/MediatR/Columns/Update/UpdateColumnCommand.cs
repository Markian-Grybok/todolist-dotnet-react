using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;

namespace MyTodoList.BLL.MediatR.Columns.Update;

public record UpdateColumnCommand(UpdateColumnDTO UpdatedColumn) : IRequest<Result<ColumnDTO>>;
