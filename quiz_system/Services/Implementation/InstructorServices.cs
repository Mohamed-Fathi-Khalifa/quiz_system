using AutoMapper;
using quiz_system.DTOS.Instructor;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Services.Implementation
{
    public class InstructorServices : IInstructorServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InstructorServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, InstructorGetDTO?)> AddInstructorAsync(InstructorAddDTO dto)
        {
            var instructor = _mapper.Map<Instructor>(dto);
            await _unitOfWork.Instructor.AddAsync(instructor);
            await _unitOfWork.SaveChangesAsync();

            var instructorGetDTO = _mapper.Map<InstructorGetDTO>(instructor);
            return (ErrorCode.NoError, instructorGetDTO);
        }

        public async Task<(ErrorCode, IEnumerable<InstructorGetDTO>)> GetAllInstructorsAsync()
        {
            var instructors = _unitOfWork.Instructor.GetAllAsync();
            var instructorsDTOs = _mapper.Map<IEnumerable<InstructorGetDTO>>(instructors);
            return (ErrorCode.NoError, instructorsDTOs);
        }

        public Task<(ErrorCode, InstructorGetDTO?)> UpdateInstructorAsync(InstructorUpdateDTO dto)
        {
            // Implementation
            throw new NotImplementedException();
        }

        public Task<ErrorCode> DeleteInstructorAsync(int id)
        {
            // Implementation
            throw new NotImplementedException();
        }

        public Task<(ErrorCode, InstructorGetDTO?)> GetInstructorByIdAsync(int id)
        {
            // Implementation
            throw new NotImplementedException();
        }
    }
}


