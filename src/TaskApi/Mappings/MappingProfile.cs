namespace TaskApi.Mappings;

using AutoMapper;
using TaskCore.DTOs;
using TaskCore.Entities;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TaskItem, TaskResponseDto>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username));
        
        CreateMap<TaskCreateDto, TaskItem>();
        CreateMap<TaskUpdateDto, TaskItem>();
    }
}