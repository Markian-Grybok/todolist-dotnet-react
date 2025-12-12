using AutoMapper;
using MyTodoList.BLL.DTO.Jobs;
using MyTodoList.DAL.Entities.Jobs;

namespace MyTodoList.BLL.Mapping.Jobs;

public class JobProfile : Profile
{
    public JobProfile()
    {
        // CreateDTO → Entity
        CreateMap<CreateJobDTO, Job>()
            .ForMember(dest => dest.Position, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Column, opt => opt.Ignore())
            .ForMember(dest => dest.JobLabels, opt => opt.Ignore());

        // UpdateDTO → Entity
        CreateMap<UpdateJobDTO, Job>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Column, opt => opt.Ignore())
            .ForMember(dest => dest.JobLabels, opt => opt.Ignore());

        // Entity → ResponseDTO
        CreateMap<Job, JobDTO>()
            .ForMember(dest => dest.Labels, opt => opt.MapFrom(src =>
                src.JobLabels.Select(jl => jl.Label).ToList()));
    }
}
