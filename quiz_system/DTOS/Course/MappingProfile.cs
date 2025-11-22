using AutoMapper;

namespace quiz_system.DTOS.Course
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<CourseAddDTO, Models.Course>();
            CreateMap<CourseUpdateDTO, Models.Course>();
            CreateMap<Models.Course, CourseGetDTO>();
        }
    }
}
