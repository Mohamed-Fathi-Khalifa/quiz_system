using AutoMapper;

namespace quiz_system.DTOS.ExamAssignment
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Source, Destination
            CreateMap<ExamAssignmentAddDTO, Models.ExamAssignment>();
            CreateMap<ExamAssignmentUpdateDTO, Models.ExamAssignment>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); 
            CreateMap<Models.ExamAssignment, ExamAssignmentGetDTO>();
        }
    }
}
