using AutoMapper;

namespace quiz_system.DTOS.Choice
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<ChoiceAddDTO, Models.Choice>();
            CreateMap<ChoiceUpdateDTO, Models.Choice>();
            CreateMap<Models.Choice, ChoiceGetDTO>();
        }
    }
}