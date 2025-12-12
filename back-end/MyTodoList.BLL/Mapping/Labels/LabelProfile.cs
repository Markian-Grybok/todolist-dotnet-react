using AutoMapper;
using MyTodoList.BLL.DTO.Labels;
using MyTodoList.DAL.Entities.Labels;

namespace MyTodoList.BLL.Mapping.Labels;

public class LabelProfile : Profile
{
    public LabelProfile()
    {
        // CreateDTO → Entity
        CreateMap<CreateLabelDTO, Label>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Entity → ResponseDTO
        CreateMap<Label, LabelDTO>();
    }
}
