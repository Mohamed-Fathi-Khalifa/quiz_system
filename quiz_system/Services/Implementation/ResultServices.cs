using AutoMapper;
using quiz_system.DTOS.Result;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models;
using quiz_system.Models.Enums;

namespace quiz_system.Services
{
    public class ResultServices : IResultServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ResultServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, ResultGetDTO?)> AddResultAsync(ResultAddDTO dto)
        {
            if (!await _unitOfWork.Student.IsExistAsync(s => s.ID == dto.StudentId))
            {
                return (ErrorCode.UserNotFound, null); // Student not found
            }
            if (!await _unitOfWork.Exam.IsExistAsync(e => e.ID == dto.ExamId))
            {
                return (ErrorCode.NotFound, null); // Exam not found
            }
            var assignment = await _unitOfWork.ExamAssignment.FindAsync(ea => ea.ID == dto.ExamAssignmentId);
            if (assignment == null)
            {
                return (ErrorCode.NotFound, null); // Assignment not found
            }

            
            if (await _unitOfWork.Result.IsExistAsync(r => r.ExamAssignmentId == dto.ExamAssignmentId && r.IsDeleted != true))
            {
                return (ErrorCode.Conflict, null); // Result already exists for this assignment
            }

            var entity = _mapper.Map<Result>(dto);

            await _unitOfWork.Result.AddAsync(entity);

            
            assignment.IsTaken = true;
            assignment.IsCompleted = true;
            assignment.CompletedAt = dto.SubmittedAt;
            await _unitOfWork.ExamAssignment.UpdateAsync(assignment);

            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ResultGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<ResultGetDTO>)> GetAllResultsAsync()
        {
            var entities = await _unitOfWork.Result.FindAllAsync(r => r.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<ResultGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<ResultGetDTO>)> GetResultsByStudentIdAsync(int studentId)
        {
            var entities = await _unitOfWork.Result.FindAllAsync(r => r.StudentId == studentId && r.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<ResultGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<ResultGetDTO>)> GetResultsByExamIdAsync(int examId)
        {
            var entities = await _unitOfWork.Result.FindAllAsync(r => r.ExamId == examId && r.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<ResultGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, ResultGetDTO?)> GetResultByIdAsync(int id)
        {
            var entity = await _unitOfWork.Result.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<ResultGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, ResultGetDTO?)> UpdateResultAsync(ResultUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.Result.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            
            if (dto.TotalScore.HasValue) existingEntity.TotalScore = dto.TotalScore;
            if (dto.SubmittedAt.HasValue) existingEntity.SubmittedAt = dto.SubmittedAt;

            await _unitOfWork.Result.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ResultGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteResultAsync(int id)
        {
            var entity = await _unitOfWork.Result.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true; // Soft Delete
            await _unitOfWork.Result.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}