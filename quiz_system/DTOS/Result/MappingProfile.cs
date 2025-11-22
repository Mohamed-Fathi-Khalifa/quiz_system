using AutoMapper;

namespace quiz_system.DTOS.Result
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ResultAddDTO, Models.Result>();
            CreateMap<ResultUpdateDTO, Models.Result>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); 
            CreateMap<Models.Result, ResultGetDTO>();
        }
    }
}