using AutoMapper;
using quiz_system.DTOS.Course;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Services.Implementation
{
    public class CourseServices : ICourseServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CourseServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, CourseGetDTO?)> AddCourseAsync(CourseAddDTO dto)
        {
            var entity = _mapper.Map<Course>(dto);

            if (!(await _unitOfWork.Instructor.IsExistAsync(i => i.ID == dto.InstructorId)))
            {
                return (ErrorCode.NotFound, null); 
            }

            await _unitOfWork.Course.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<CourseGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<CourseGetDTO>)> GetAllCoursesAsync()
        {
            var entities = await _unitOfWork.Course.FindAllAsync( c => !c.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<CourseGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, CourseGetDTO?)> GetCourseByIdAsync(int id)
        {
            var entity = await _unitOfWork.Course.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<CourseGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, CourseGetDTO?)> UpdateCourseAsync(CourseUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.Course.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            if (!(await _unitOfWork.Instructor.IsExistAsync(i => i.ID == dto.InstructorId)))
            {
                return (ErrorCode.NotFound, null);
            }

            _mapper.Map(dto, existingEntity);
            await _unitOfWork.Course.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<CourseGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteCourseAsync(int id)
        {
            var entity = await _unitOfWork.Course.GetByIdAsync(id);
            if (entity == null)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true; // Soft Delete
            await _unitOfWork.Course.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}
