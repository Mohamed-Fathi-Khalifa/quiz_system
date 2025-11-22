using Microsoft.AspNetCore.Mvc;
using quiz_system.DTOS.Choice;
using quiz_system.Interfaces.Services;
using quiz_system.Models.Enums;

namespace quiz_system.Controllers
{
    [Route("api/[controller]/[Action]")] 
    [ApiController]
    public class ChoiceController : ControllerBase
    {
        private readonly IChoiceServices _choiceServices;

        public ChoiceController(IChoiceServices choiceServices)
        {
            _choiceServices = choiceServices;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ChoiceAddDTO dto)
        {
            var (errorCode, resultDto) = await _choiceServices.AddChoiceAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "The specified Question was not found." }),
                _ => BadRequest(new { Error = "Failed to add choice." })
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (errorCode, resultDtos) = await _choiceServices.GetAllChoicesAsync();
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var (errorCode, resultDto) = await _choiceServices.GetChoiceByIdAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(resultDto) : NotFound();
        }

        [HttpGet("ByQuestion/{questionId}")]
        public async Task<IActionResult> GetByQuestionId(int questionId)
        {
            var (errorCode, resultDtos) = await _choiceServices.GetChoicesByQuestionIdAsync(questionId);
            return errorCode == ErrorCode.NoError ? Ok(resultDtos) : StatusCode(500);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ChoiceUpdateDTO dto)
        {
            var (errorCode, resultDto) = await _choiceServices.UpdateChoiceAsync(dto);

            return errorCode switch
            {
                ErrorCode.NoError => Ok(resultDto),
                ErrorCode.NotFound => NotFound(new { Error = "Choice or associated Question not found." }),
                _ => BadRequest(new { Error = "Failed to update choice." })
            };
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var errorCode = await _choiceServices.DeleteChoiceAsync(id);
            return errorCode == ErrorCode.NoError ? Ok(true) : NotFound();
        }
    }
}