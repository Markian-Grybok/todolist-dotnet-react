using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Labels.GetById;

public class GetLabelByIdHandler : IRequestHandler<GetLabelByIdQuery, Result<LabelDTO>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public GetLabelByIdHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<LabelDTO>> Handle(GetLabelByIdQuery request, CancellationToken cancellationToken)
    {
        var label = await _repository.LabelRepository
            .GetFirstOrDefaultAsync(c => c.Id == request.LabelId);

        if (label == null)
        {
            throw new NullReferenceException($"Label with ID {request.LabelId} not found");
        }

        return Result.Ok(_mapper.Map<LabelDTO>(label));
    }
}
