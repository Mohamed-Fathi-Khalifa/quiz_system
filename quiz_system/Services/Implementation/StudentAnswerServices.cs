using AutoMapper;
using quiz_system.DTOS.StudentAnswer;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models;
using quiz_system.Models.Enums;

namespace quiz_system.Services
{
    public class StudentAnswerServices : IStudentAnswerServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StudentAnswerServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, StudentAnswerGetDTO?)> AddAnswerAsync(StudentAnswerAddDTO dto)
        {
            
            if (!await _unitOfWork.ExamAssignment.IsExistAsync(ea => ea.ID == dto.ExamAssignmentId))
            {
                return (ErrorCode.NotFound, null); // Assignment not found
            }
            if (!await _unitOfWork.Question.IsExistAsync(q => q.ID == dto.QuestionId))
            {
                return (ErrorCode.NotFound, null); // Question not found
            }

            
            if (await _unitOfWork.StudentAnswer.IsExistAsync(sa =>
                sa.ExamAssignmentId == dto.ExamAssignmentId && sa.QuestionId == dto.QuestionId && sa.IsDeleted != true))
            {
                return (ErrorCode.Conflict, null); // Answer already exists
            }

            var entity = _mapper.Map<StudentAnswer>(dto);

            
            if (dto.ChoiceId.HasValue)
            {
                var choice = await _unitOfWork.Choice.FindAsync(c => c.ID == dto.ChoiceId);
                
                if (choice != null && choice.IsCorrect == true)
                {
                    entity.Score = 1;
                }
                else
                {
                    entity.Score = 0;
                }
            }
            

            await _unitOfWork.StudentAnswer.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<StudentAnswerGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<StudentAnswerGetDTO>)> GetAnswersByAssignmentIdAsync(int assignmentId)
        {
            var entities = await _unitOfWork.StudentAnswer.FindAllAsync(sa => sa.ExamAssignmentId == assignmentId && sa.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<StudentAnswerGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, StudentAnswerGetDTO?)> GetAnswerByIdAsync(int id)
        {
            var entity = await _unitOfWork.StudentAnswer.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<StudentAnswerGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, StudentAnswerGetDTO?)> UpdateAnswerAsync(StudentAnswerUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.StudentAnswer.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            
            _mapper.Map(dto, existingEntity);

            
            if (dto.ChoiceId.HasValue && existingEntity.QuestionId.HasValue)
            {
                var choice = await _unitOfWork.Choice.FindAsync(c => c.ID == dto.ChoiceId);
                if (choice != null && choice.IsCorrect == true)
                {
                    existingEntity.Score = 1;
                }
                else
                {
                    existingEntity.Score = 0;
                }
            }

            await _unitOfWork.StudentAnswer.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<StudentAnswerGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteAnswerAsync(int id)
        {
            var entity = await _unitOfWork.StudentAnswer.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true; // Soft Delete
            await _unitOfWork.StudentAnswer.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}