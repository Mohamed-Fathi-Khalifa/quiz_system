using AutoMapper;
using quiz_system.Models;
namespace quiz_system.DTOS.Student;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<StudentAddDTO, Models.Student>();
        CreateMap<StudentUpdateDTO, Models.Student>();
        CreateMap<Models.Student, StudentGetDTO>();

        CreateMap<DTOS.Instructor.InstructorAddDTO, Models.Instructor>();
        CreateMap<DTOS.Instructor.InstructorUpdateDTO, Models.Instructor>();
        CreateMap<Models.Instructor, DTOS.Instructor.InstructorGetDTO>();

        // Removed mappings for undefined Course DTOs
    }
}
