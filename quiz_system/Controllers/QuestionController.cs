using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Question;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;
using quiz_system.Models; 

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionServices _questionServices;

        public QuestionController(IQuestionServices questionServices)
        {
            _questionServices = questionServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] QuestionAddDTO dto)
        {
            var (errorCode, resultDto) = await _questionServices.AddQuestionAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Instructor not found." }),
                _ => BadRequest(new { Error = "Failed to add question." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _questionServices.GetAllQuestionsAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _questionServices.GetQuestionByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByInstructor/{instructorId}")]
        public async Task<IActionResult> GetByInstructorId(int instructorId)
        {
            var (errorCode, resultDtos) = await _questionServices.GetQuestionsByInstructorIdAsync(instructorId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : NotFound();
        }

        [HttpGet("ByLevel/{level}")]
        public async Task<IActionResult> GetByLevel(QuestionLevel level)
        {
            var (errorCode, resultDtos) = await _questionServices.GetQuestionsByLevelAsync(level);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : NotFound();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] QuestionUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _questionServices.UpdateQuestionAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Question or Instructor not found." }),
                _ => BadRequest(new { Error = "Failed to update question." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _questionServices.DeleteQuestionAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}