using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;

namespace MyTodoList.BLL.MediatR.Columns.Create;

public record CreateColumnCommand(CreateColumnDTO NewColumn) : IRequest<Result<ColumnDTO>>;