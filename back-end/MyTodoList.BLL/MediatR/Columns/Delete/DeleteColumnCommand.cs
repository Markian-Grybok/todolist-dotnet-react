using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;

namespace MyTodoList.BLL.MediatR.Columns.Delete;

public record DeleteColumnCommand(int ColumnId) : IRequest<Result<ColumnDTO>>;
