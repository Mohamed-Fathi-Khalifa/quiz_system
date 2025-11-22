using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.ExamQuestion;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")] 
    [ApiController]
    public class ExamQuestionController : ControllerBase
    {
        private readonly IExamQuestionServices _examQuestionServices;

        public ExamQuestionController(IExamQuestionServices examQuestionServices)
        {
            _examQuestionServices = examQuestionServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ExamQuestionAddDTO dto)
        {
            var (errorCode, resultDto) = await _examQuestionServices.AddQuestionToExamAsync(dto);
            
            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Exam or Question not found." }),
                ErrorCode.Conflict => Conflict(new { Error = "Question is already linked to this exam." }),
                _ => BadRequest(new { Error = "Failed to add question to exam." })
            };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _examQuestionServices.GetExamQuestionByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }
        
        [HttpGet("ByExam/{examId}")]
        public async Task<IActionResult> GetByExamId(int examId)
        {
            var (errorCode, resultDtos) = await _examQuestionServices.GetQuestionsByExamIdAsync(examId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpPut("UpdateOrder")]
        public async Task<IActionResult> UpdateOrder([FromBody] ExamQuestionUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _examQuestionServices.UpdateQuestionOrderAsync(dto);
            
            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Exam question link not found." }),
                _ => BadRequest(new { Error = "Failed to update question order." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _examQuestionServices.RemoveQuestionFromExamAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}