using AutoMapper;

namespace quiz_system.DTOS.Exam
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<ExamAddDTO, Models.Exam>();
            CreateMap<ExamUpdateDTO, Models.Exam>();
            CreateMap<Models.Exam, ExamGetDTO>();
        }
    }
}
