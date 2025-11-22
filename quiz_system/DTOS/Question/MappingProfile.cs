using AutoMapper;

namespace quiz_system.DTOS.Question
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<QuestionAddDTO, Models.Question>();
            CreateMap<QuestionUpdateDTO, Models.Question>();
            CreateMap<Models.Question, QuestionGetDTO>();
        }
    }
}
