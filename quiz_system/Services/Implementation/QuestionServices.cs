using AutoMapper;
using quiz_system.DTOS.Question;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models;
using quiz_system.Models.Enums;

namespace quiz_system.Services
{
    public class QuestionServices : IQuestionServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuestionServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, QuestionGetDTO?)> AddQuestionAsync(QuestionAddDTO dto)
        {
            if (!await _unitOfWork.Instructor.IsExistAsync(i => i.ID == dto.InstructorId))
            {
                return (ErrorCode.NotFound, null); // Instructor not found
            }

            var entity = _mapper.Map<Question>(dto);

            await _unitOfWork.Question.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<QuestionGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<QuestionGetDTO>)> GetAllQuestionsAsync()
        {
            var entities = await _unitOfWork.Question.FindAllAsync(q => q.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<QuestionGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<QuestionGetDTO>)> GetQuestionsByInstructorIdAsync(int instructorId)
        {
            var entities = await _unitOfWork.Question.FindAllAsync(q => q.InstructorId == instructorId && q.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<QuestionGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<QuestionGetDTO>)> GetQuestionsByLevelAsync(QuestionLevel level)
        {
            var entities = await _unitOfWork.Question.FindAllAsync(q => q.Level == level && q.IsDeleted != true);
            var dtos = _mapper.Map<IEnumerable<QuestionGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, QuestionGetDTO?)> GetQuestionByIdAsync(int id)
        {
            var entity = await _unitOfWork.Question.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<QuestionGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, QuestionGetDTO?)> UpdateQuestionAsync(QuestionUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.Question.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted == true)
            {
                return (ErrorCode.NotFound, null);
            }

            if (dto.InstructorId.HasValue && !(await _unitOfWork.Instructor.IsExistAsync(i => i.ID == dto.InstructorId)))
            {
                return (ErrorCode.NotFound, null);
            }

            _mapper.Map(dto, existingEntity);

            await _unitOfWork.Question.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<QuestionGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteQuestionAsync(int id)
        {
            var entity = await _unitOfWork.Question.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return ErrorCode.NotFound;
            }

            var choices = await _unitOfWork.Choice.FindAllAsync(c => c.QuestionId == id && c.IsDeleted != true);
            if (choices.Any())
            {
                foreach (var choice in choices)
                {
                    choice.IsDeleted = true;
                }
                await _unitOfWork.Choice.UpdateRangeAsync(choices);
            }

            entity.IsDeleted = true; // Soft Delete للسؤال نفسه
            await _unitOfWork.Question.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}