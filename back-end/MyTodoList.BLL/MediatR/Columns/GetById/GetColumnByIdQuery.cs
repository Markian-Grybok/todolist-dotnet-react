using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;

namespace MyTodoList.BLL.MediatR.Columns.GetById;

public record GetColumnByIdQuery(int ColumnId) : IRequest<Result<ColumnDTO>>;
