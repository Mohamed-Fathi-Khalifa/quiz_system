using AutoMapper;
using quiz_system.DTOS.ExamQuestion;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Services.Implementation
{
    public class ExamQuestionServices : IExamQuestionServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamQuestionServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, ExamQuestionGetDTO?)> AddQuestionToExamAsync(ExamQuestionAddDTO dto)
        {
            if (!await _unitOfWork.Exam.IsExistAsync(e => e.ID == dto.ExamId))
            {
                return (ErrorCode.NotFound, null); // Exam not found
            }
            if (!await _unitOfWork.Question.IsExistAsync(q => q.ID == dto.QuestionId))
            {
                return (ErrorCode.NotFound, null); // Question not found
            }

            bool isAlreadyAdded = await _unitOfWork.ExamQuestion.IsExistAsync(eq =>
                eq.ExamId == dto.ExamId && eq.QuestionId == dto.QuestionId && eq.IsDeleted != true);

            if (isAlreadyAdded)
            {
                return (ErrorCode.Conflict, null);
            }

            var entity = _mapper.Map<ExamQuestion>(dto);

            if (entity.Order == null)
            {
                long maxOrder = await _unitOfWork.ExamQuestion.MaxAsync(eq => eq.Order ?? 0,
                                                                        eq => eq.ExamId == dto.ExamId);
                entity.Order = (int)maxOrder + 1;
            }

            await _unitOfWork.ExamQuestion.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ExamQuestionGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, ExamQuestionGetDTO?)> UpdateQuestionOrderAsync(ExamQuestionUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.ExamQuestion.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            existingEntity.Order = dto.Order;

            await _unitOfWork.ExamQuestion.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ExamQuestionGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> RemoveQuestionFromExamAsync(int id)
        {
            var entity = await _unitOfWork.ExamQuestion.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true;
            await _unitOfWork.ExamQuestion.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }

        public async Task<(ErrorCode, ExamQuestionGetDTO?)> GetExamQuestionByIdAsync(int id)
        {
            var entity = await _unitOfWork.ExamQuestion.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }
            return (ErrorCode.NoError, _mapper.Map<ExamQuestionGetDTO>(entity));
        }

        public async Task<(ErrorCode, IEnumerable<ExamQuestionGetDTO>)> GetQuestionsByExamIdAsync(int examId)
        {
            var entities = await _unitOfWork.ExamQuestion.FindAllAsync(
                orderBy: eq => eq.Order,
                isDesc: false,
                criteria: eq => eq.ExamId == examId && eq.IsDeleted != true
            );
            var dtos = _mapper.Map<IEnumerable<ExamQuestionGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }
    }
}
