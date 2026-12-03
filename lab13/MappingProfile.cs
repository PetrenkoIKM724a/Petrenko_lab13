using AutoMapper;
using ProjectTasksApi.DTOs;
using TaskModel = ProjectTasksApi.Models.Task;

namespace ProjectTasksApi
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ReverseMap() дозволяє мапити і Task -> TaskDto (для GET), і TaskDto -> Task (для POST)
            CreateMap<TaskModel, TaskDto>().ReverseMap();
        }
    }
}