using AutoMapper;
using quiz_system.DTOS.Choice;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Services.Implementation
{
    public class ChoiceServices : IChoiceServices    
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ChoiceServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ErrorCode, ChoiceGetDTO?)> AddChoiceAsync(ChoiceAddDTO dto)
        {
            if (dto.QuestionId.HasValue && !(await _unitOfWork.Question.IsExistAsync(q => q.ID == dto.QuestionId)))
            {
                return (ErrorCode.NotFound, null); // Question not found
            }

            var entity = _mapper.Map<Choice>(dto);

            await _unitOfWork.Choice.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ChoiceGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<ChoiceGetDTO>)> GetAllChoicesAsync()
        {
            var entities = await _unitOfWork.Choice.FindAllAsync(c => !c.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<ChoiceGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<ChoiceGetDTO>)> GetChoicesByQuestionIdAsync(int questionId)
        {
            var entities = await _unitOfWork.Choice.FindAllAsync(c => c.QuestionId == questionId && !c.IsDeleted);
            var dtos = _mapper.Map<IEnumerable<ChoiceGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, ChoiceGetDTO?)> GetChoiceByIdAsync(int id)
        {
            var entity = await _unitOfWork.Choice.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<ChoiceGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }

        public async Task<(ErrorCode, ChoiceGetDTO?)> UpdateChoiceAsync(ChoiceUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.Choice.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted)
            {
                return (ErrorCode.NotFound, null);
            }

            if (dto.QuestionId.HasValue && dto.QuestionId != existingEntity.QuestionId)
            {
                if (!(await _unitOfWork.Question.IsExistAsync(q => q.ID == dto.QuestionId)))
                {
                    return (ErrorCode.NotFound, null); // Question not found
                }
            }

            _mapper.Map(dto, existingEntity);
            await _unitOfWork.Choice.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ChoiceGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<ErrorCode> DeleteChoiceAsync(int id)
        {
            var entity = await _unitOfWork.Choice.GetByIdAsync(id);
            if (entity == null)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true; // Soft Delete
            await _unitOfWork.Choice.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}
