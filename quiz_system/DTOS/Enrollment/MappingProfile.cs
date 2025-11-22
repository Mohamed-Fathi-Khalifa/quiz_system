using AutoMapper;

namespace quiz_system.DTOS.Enrollment
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<EnrollmentAddDTO, Models.Enrollment>();
            CreateMap<EnrollmentUpdateDTO, Models.Enrollment>();
            CreateMap<Models.Enrollment, EnrollmentGetDTO>();
        }
    }
}