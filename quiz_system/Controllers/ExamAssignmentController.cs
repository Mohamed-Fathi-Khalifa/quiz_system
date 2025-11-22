using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.ExamAssignment;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ExamAssignmentController : ControllerBase
    {
        private readonly IExamAssignmentServices _assignmentServices;

        public ExamAssignmentController(IExamAssignmentServices assignmentServices)
        {
            _assignmentServices = assignmentServices;
        }

        [HttpPost]
        public async Task<IActionResult> Assign([FromBody] ExamAssignmentAddDTO dto)
        {
            var (errorCode, resultDto) = await _assignmentServices.AddExamAssignmentAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.UserNotFound => NotFound(new { Error = "Student not found." }),
                ErrorCode.NotFound => NotFound(new { Error = "Exam not found." }),
                ErrorCode.Conflict => Conflict(new { Error = "Exam is already assigned to this student." }),
                _ => BadRequest(new { Error = "Failed to assign exam." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _assignmentServices.GetAllExamAssignmentsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _assignmentServices.GetExamAssignmentByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByStudent/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId)
        {
            var (errorCode, resultDtos) = await _assignmentServices.GetAssignmentsByStudentIdAsync(studentId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("ByExam/{examId}")]
        public async Task<IActionResult> GetByExamId(int examId)
        {
            var (errorCode, resultDtos) = await _assignmentServices.GetAssignmentsByExamIdAsync(examId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ExamAssignmentUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _assignmentServices.UpdateExamAssignmentAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Assignment record not found." }),
                _ => BadRequest(new { Error = "Failed to update assignment." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _assignmentServices.DeleteExamAssignmentAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}