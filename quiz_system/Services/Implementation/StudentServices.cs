using AutoMapper;
using quiz_system.DTOS.Student;
using quiz_system.Interfaces;
using quiz_system.Models;
using quiz_system.Models.Enums;

namespace quiz_system.Services.Implementation
{
    public class StudentServices : IStudentServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, StudentGetDTO?)> AddStudentAsync(StudentAddDTO dto)
        {
            var student = _mapper.Map<Student>(dto);
            await _unitOfWork.Student.AddAsync(student);
            await _unitOfWork.SaveChangesAsync();

            var studentGetDTO = _mapper.Map<StudentGetDTO>(student);
            return (ErrorCode.NoError, studentGetDTO);
        }

        public async Task<(ErrorCode, IEnumerable<StudentGetDTO>)> GetAllStudentsAsync()
        {
            var students = _unitOfWork.Student.GetAllAsync();
            var studentsDTOs = _mapper.Map<IEnumerable<StudentGetDTO>>(students);
            return (ErrorCode.NoError, studentsDTOs);
        }

        public async Task<ErrorCode> DeleteStudentAsync(int id)
        {
            var student = await _unitOfWork.Student.GetByIdAsync(id);
            if (student == null)
            {
                return ErrorCode.NotFound;
            }
            // Soft Delete
            student.IsDeleted = true;
            await _unitOfWork.Student.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }

        public async Task<(ErrorCode, StudentGetDTO?)> GetStudentByIdAsync(int id)
        {
            var student = await _unitOfWork.Student.GetByIdAsync(id);
            if (student == null || student.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }
            var dto = _mapper.Map<StudentGetDTO>(student);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, StudentGetDTO?)> UpdateStudentAsync(StudentUpdateDTO dto)
        {
            var existingStudent = await _unitOfWork.Student.GetByIdAsync(dto.ID);
            if (existingStudent == null || existingStudent.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            _mapper.Map(dto, existingStudent);
            await _unitOfWork.Student.UpdateAsync(existingStudent);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<StudentGetDTO>(existingStudent);
            return (ErrorCode.NoError, resultDto);
        }
    }
}
