using Microsoft.AspNetCore.Mvc;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.BLL.MediatR.Columns.Update;
using MyTodoList.BLL.MediatR.Jobs.Create;
using MyTodoList.BLL.MediatR.Jobs.Delete;
using MyTodoList.BLL.MediatR.Jobs.GetAll;
using MyTodoList.BLL.MediatR.Jobs.GetById;
using MyTodoList.BLL.MediatR.Jobs.MoveJob;
using MyTodoList.BLL.MediatR.Jobs.Update;

namespace MyTodoList.WebApi.Controllers.Jobs;

public class JobController : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobDTO createJobDTO)
    {
        return HandleResult(await Mediator.Send(new CreateJobCommand(createJobDTO)));
    }

    [HttpPost]
    public async Task<IActionResult> Move([FromBody] MoveJobDTO moveData)
    {
        return HandleResult(await Mediator.Send(new MoveJobCommand(moveData)));
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateJobDTO updatedJob)
    {
        return HandleResult(await Mediator.Send(new UpdateJobCommand(updatedJob)));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        return HandleResult(await Mediator.Send(new DeleteJobCommand(id)));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return HandleResult(await Mediator.Send(new GetAllJobQuery()));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        return HandleResult(await Mediator.Send(new GetJobByIdQuery(id)));
    }
}
