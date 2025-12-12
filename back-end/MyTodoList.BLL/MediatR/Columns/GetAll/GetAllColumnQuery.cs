using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Columns;

namespace MyTodoList.BLL.MediatR.Columns.GetAll;

public record GetAllColumnQuery : IRequest<Result<IEnumerable<ColumnDTO>>>;
