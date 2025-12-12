using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.BLL.MediatR.Columns.Create;
using MyTodoList.BLL.MediatR.Columns.Delete;
using MyTodoList.BLL.MediatR.Columns.GetAll;
using MyTodoList.BLL.MediatR.Columns.GetById;
using MyTodoList.BLL.MediatR.Columns.Update;

namespace MyTodoList.WebApi.Controllers.Columns;

public class ColumnController : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateColumnDTO createColumnDTO)
    {
        return HandleResult(await Mediator.Send(new CreateColumnCommand(createColumnDTO)));
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateColumnDTO updatedColumn)
    {
        return HandleResult(await Mediator.Send(new UpdateColumnCommand(updatedColumn)));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        return HandleResult(await Mediator.Send(new DeleteColumnCommand(id)));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return HandleResult(await Mediator.Send(new GetAllColumnQuery()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        return HandleResult(await Mediator.Send(new GetColumnByIdQuery(id)));
    }

}