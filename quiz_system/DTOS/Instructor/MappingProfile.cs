using AutoMapper;

namespace quiz_system.DTOS.Instructor
{
    public class MappingProfile : Profile
    {
            public MappingProfile()
            {
                CreateMap<InstructorAddDTO, Models.Instructor>();
                CreateMap<InstructorUpdateDTO, Models.Instructor>();
                CreateMap<Models.Instructor, InstructorGetDTO>();
            }
        }

    

}
