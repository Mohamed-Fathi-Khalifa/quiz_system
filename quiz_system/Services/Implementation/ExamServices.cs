using AutoMapper;
using quiz_system.DTOS.Exam;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models;
using quiz_system.Models.Enums;

namespace quiz_system.Services
{
    public class ExamServices : IExamServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, ExamGetDTO?)> AddExamAsync(ExamAddDTO dto)
        {

            if (dto.CourseId.HasValue && !(await _unitOfWork.Course.IsExistAsync(c => c.ID == dto.CourseId)))
            {
                return (ErrorCode.NotFound, null); // Course not found
            }
            if (dto.InstructorId.HasValue && !(await _unitOfWork.Instructor.IsExistAsync(i => i.ID == dto.InstructorId)))
            {
                return (ErrorCode.NotFound, null); // Instructor not found
            }

            var entity = _mapper.Map<Exam>(dto);

            await _unitOfWork.Exam.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ExamGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<ExamGetDTO>)> GetAllExamsAsync()
        {
            var entities = await _unitOfWork.Exam.FindAllAsync(e => !e.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<ExamGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<ExamGetDTO>)> GetExamsByCourseIdAsync(int courseId)
        {
            var entities = await _unitOfWork.Exam.FindAllAsync(e => e.CourseId == courseId && !e.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<ExamGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, ExamGetDTO?)> GetExamByIdAsync(int id)
        {
            var entity = await _unitOfWork.Exam.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<ExamGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, ExamGetDTO?)> UpdateExamAsync(ExamUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.Exam.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            if (dto.CourseId.HasValue && !(await _unitOfWork.Course.IsExistAsync(c => c.ID == dto.CourseId)))
            {
                return (ErrorCode.NotFound, null); // Course not found
            }
            if (dto.InstructorId.HasValue && !(await _unitOfWork.Instructor.IsExistAsync(i => i.ID == dto.InstructorId)))
            {
                return (ErrorCode.NotFound, null); // Instructor not found
            }

            _mapper.Map(dto, existingEntity);
            await _unitOfWork.Exam.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ExamGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteExamAsync(int id)
        {
            var entity = await _unitOfWork.Exam.GetByIdAsync(id);
            if (entity == null)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true; // Soft Delete
            await _unitOfWork.Exam.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}