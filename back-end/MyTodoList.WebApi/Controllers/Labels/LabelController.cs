using Microsoft.AspNetCore.Mvc;
using MyTodoList.BLL.DTO.Labels;
using MyTodoList.BLL.MediatR.Labels.Create;
using MyTodoList.BLL.MediatR.Labels.Delete;
using MyTodoList.BLL.MediatR.Labels.GetAll;
using MyTodoList.BLL.MediatR.Labels.GetById;

namespace MyTodoList.WebApi.Controllers.Labels;

public class LabelController : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLabelDTO createLabelDTO)
    {
        return HandleResult(await Mediator.Send(new CreateLabelCommand(createLabelDTO)));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        return HandleResult(await Mediator.Send(new DeleteLabelCommand(id)));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return HandleResult(await Mediator.Send(new GetAllLabelQuery()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        return HandleResult(await Mediator.Send(new GetLabelByIdQuery(id)));
    }
}
