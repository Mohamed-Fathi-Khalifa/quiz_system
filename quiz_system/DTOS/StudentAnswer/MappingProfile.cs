using AutoMapper;

namespace quiz_system.DTOS.StudentAnswer
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentAnswerAddDTO, Models.StudentAnswer>();
            CreateMap<StudentAnswerUpdateDTO, Models.StudentAnswer>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Models.StudentAnswer, StudentAnswerGetDTO>();
        }
    }
}
