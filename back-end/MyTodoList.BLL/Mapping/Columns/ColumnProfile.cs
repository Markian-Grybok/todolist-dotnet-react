using AutoMapper;
using MyTodoList.BLL.DTO.Columns;
using MyTodoList.DAL.Entities.Columns;

namespace MyTodoList.BLL.Mapping.Columns;

public class ColumnProfile : Profile
{
    public ColumnProfile()
    {
        // CreateDTO → Entity
        CreateMap<CreateColumnDTO, Column>()
            .ForMember(dest => dest.Position, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Jobs, opt => opt.Ignore());

        // UpdateDTO → Entity
        CreateMap<UpdateColumnDTO, Column>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Jobs, opt => opt.Ignore());

        // Entity → ResponseDTO 
        CreateMap<Column, ColumnDTO>()
            .ForMember(dest => dest.Jobs, opt => opt.MapFrom(src => src.Jobs));

        // Entity → UpdateColumnDTO 
        CreateMap<Column, UpdateColumnDTO>().ReverseMap()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Jobs, opt => opt.Ignore());
    }
}
