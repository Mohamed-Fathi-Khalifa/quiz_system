using AutoMapper;
using quiz_system.DTOS.ExamAssignment;
using quiz_system.Interfaces;
using quiz_system.Interfaces.Services;
using quiz_system.Models;
using quiz_system.Models.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace quiz_system.Services
{
    public class ExamAssignmentServices : IExamAssignmentServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ExamAssignmentServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        private const string GENERAL_ERROR_MESSAGE = "An unexpected error occurred.";

        private static bool IsNotDeleted(ExamAssignment ea) => ea.IsDeleted != true;


        public async Task<(ErrorCode, ExamAssignmentGetDTO?)> AddExamAssignmentAsync(ExamAssignmentAddDTO dto)
        {
            if (!dto.StudentId.HasValue || !dto.ExamId.HasValue)
            {
                return (ErrorCode.InvalidInput, null);
            }

            if (!(await _unitOfWork.Student.IsExistAsync(s => s.ID == dto.StudentId)))
            {
                return (ErrorCode.UserNotFound, null);
            }
            if (!(await _unitOfWork.Exam.IsExistAsync(e => e.ID == dto.ExamId)))
            {
                return (ErrorCode.NotFound, null);
            }

            bool isAlreadyAssigned = await _unitOfWork.ExamAssignment.IsExistAsync(ea =>
                ea.StudentId == dto.StudentId && ea.ExamId == dto.ExamId && ea.IsDeleted != true); 

            if (isAlreadyAssigned)
            {
                return (ErrorCode.Conflict, null);
            }

            var entity = _mapper.Map<ExamAssignment>(dto);
            entity.IsTaken = false;
            entity.IsCompleted = false;

            await _unitOfWork.ExamAssignment.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ExamAssignmentGetDTO>(entity);
            return (ErrorCode.NoError, resultDto);
        }

        public async Task<(ErrorCode, IEnumerable<ExamAssignmentGetDTO>)> GetAllExamAssignmentsAsync()
        {
            var entities = await _unitOfWork.ExamAssignment.FindAllAsync(ea => ea.IsDeleted != true); // ✅ تبسيط التعبير
            var dtos = _mapper.Map<IEnumerable<ExamAssignmentGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<ExamAssignmentGetDTO>)> GetAssignmentsByStudentIdAsync(int studentId)
        {
            var entities = await _unitOfWork.ExamAssignment.FindAllAsync(ea => ea.StudentId == studentId && ea.IsDeleted != true); // ✅ تبسيط التعبير
            var dtos = _mapper.Map<IEnumerable<ExamAssignmentGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }

        public async Task<(ErrorCode, IEnumerable<ExamAssignmentGetDTO>)> GetAssignmentsByExamIdAsync(int examId)
        {
            var entities = await _unitOfWork.ExamAssignment.FindAllAsync(ea => ea.ExamId == examId && ea.IsDeleted != true); // ✅ تبسيط التعبير
            var dtos = _mapper.Map<IEnumerable<ExamAssignmentGetDTO>>(entities);
            return (ErrorCode.NoError, dtos);
        }


        public async Task<(ErrorCode, ExamAssignmentGetDTO?)> GetExamAssignmentByIdAsync(int id)
        {
            var entity = await _unitOfWork.ExamAssignment.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted == true) 
            {
                return (ErrorCode.NotFound, null);
            }

            var dto = _mapper.Map<ExamAssignmentGetDTO>(entity);
            return (ErrorCode.NoError, dto);
        }


        public async Task<(ErrorCode, ExamAssignmentGetDTO?)> UpdateExamAssignmentAsync(ExamAssignmentUpdateDTO dto)
        {
            var existingEntity = await _unitOfWork.ExamAssignment.GetByIdAsync(dto.ID);

            if (existingEntity == null || existingEntity.IsDeleted == true) 
            {
                return (ErrorCode.NotFound, null);
            }


            _mapper.Map(dto, existingEntity);


            bool updateCompletionStatus = (dto.IsTaken.HasValue && dto.IsTaken.Value) ||
                                          (dto.IsCompleted.HasValue && dto.IsCompleted.Value);

            if (updateCompletionStatus && existingEntity.IsTaken != true && existingEntity.IsCompleted != true) 
            {
                existingEntity.IsTaken = true;
                existingEntity.IsCompleted = true;
                existingEntity.CompletedAt = DateTime.Now;
            }

            await _unitOfWork.ExamAssignment.UpdateAsync(existingEntity);
            await _unitOfWork.SaveChangesAsync();

            var resultDto = _mapper.Map<ExamAssignmentGetDTO>(existingEntity);
            return (ErrorCode.NoError, resultDto);
        }


        public async Task<ErrorCode> DeleteExamAssignmentAsync(int id)
        {
            var entity = await _unitOfWork.ExamAssignment.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted == true)
            {
                return ErrorCode.NotFound;
            }

            entity.IsDeleted = true;
            await _unitOfWork.ExamAssignment.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return ErrorCode.NoError;
        }
    }
}