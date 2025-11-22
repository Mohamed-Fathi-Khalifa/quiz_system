using AutoMapper;

namespace quiz_system.DTOS.ExamQuestion
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<ExamQuestionAddDTO, Models.ExamQuestion>();
            CreateMap<ExamQuestionUpdateDTO, Models.ExamQuestion>();
            CreateMap<Models.ExamQuestion, ExamQuestionGetDTO>();
        }
    }
}
