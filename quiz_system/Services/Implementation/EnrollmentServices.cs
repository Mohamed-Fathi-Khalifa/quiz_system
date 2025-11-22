using AutoMapper;
using quiz_system.DTOS.Enrollment;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models;
using quiz_system.Models.Enums;

namespace quiz_system.Services
{
    public class EnrollmentServices : IEnrollmentServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EnrollmentServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, EnrollmentGetDTO?)> AddEnrollmentAsync(EnrollmentAddDTO dto)
        {
            if (dto.StudentId.HasValue && !(await _unitOfWork.Student.IsExistAsync(s => s.ID == dto.StudentId)))
            {
                return (ErrorCode.UserNotFound, null); 
            }
            if (dto.CourseId.HasValue && !(await _unitOfWork.Course.IsExistAsync(c => c.ID == dto.CourseId)))
            {
                return (ErrorCode.NotFound, null); // Course not found
            }

            bool isAlreadyEnrolled = await _unitOfWork.Enrollment.IsExistAsync(e =>
                e.StudentId == dto.StudentId && e.CourseId == dto.CourseId && !e.IsDeleted);

            if (isAlreadyEnrolled)
            {
                return (ErrorCode.Conflict, null); // Conflict
            }

            var entity = _mapper.Map<Enrollment>(dto);
            await _unitOfWork.Enrollment.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<EnrollmentGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<EnrollmentGetDTO>)> GetAllEnrollmentsAsync()
        {
            var entities = await _unitOfWork.Enrollment.FindAllAsync(e => !e.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<EnrollmentGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<EnrollmentGetDTO>)> GetEnrollmentsByStudentIdAsync(int studentId)
        {
            var entities = await _unitOfWork.Enrollment.FindAllAsync(e => e.StudentId == studentId && !e.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<EnrollmentGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, EnrollmentGetDTO?)> GetEnrollmentByIdAsync(int id)
        {
            var entity = await _unitOfWork.Enrollment.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<EnrollmentGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, EnrollmentGetDTO?)> UpdateEnrollmentAsync(EnrollmentUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.Enrollment.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }


            _mapper.Map(dto, existingEntity);
            await _unitOfWork.Enrollment.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<EnrollmentGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteEnrollmentAsync(int id)
        {
            var entity = await _unitOfWork.Enrollment.GetByIdAsync(id);
            if (entity == null)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true; // Soft Delete (Unenroll)
            await _unitOfWork.Enrollment.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}