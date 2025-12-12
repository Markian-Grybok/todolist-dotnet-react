using AutoMapper;
using FluentResults;
using MediatR;
using MyTodoList.BLL.DTO.Labels;
using MyTodoList.DAL.Repositories.Interfaces.Base;

namespace MyTodoList.BLL.MediatR.Labels.GetAll;

public class GetAllLabelHandler : IRequestHandler<GetAllLabelQuery, Result<IEnumerable<LabelDTO>>>
{
    private readonly IRepositoryWrapper _repository;
    private readonly IMapper _mapper;

    public GetAllLabelHandler(IRepositoryWrapper repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<LabelDTO>>> Handle(GetAllLabelQuery request, CancellationToken cancellationToken)
    {
        var labels = await _repository.LabelRepository.GetAllAsync();

        if (labels == null)
        {
            return Result.Fail(new Error("Cant getAll labels"));
        }

        return Result.Ok(_mapper.Map<IEnumerable<LabelDTO>>(labels));
    }
}

