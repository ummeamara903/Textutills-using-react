using Microsoft.AspNetCore.Mvc;
using PaperMaker.Dto;
using PaperMaker.Interface;
using PaperMaker.models;


namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionRepository _repository;

        public QuestionController(IQuestionRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetAllQuestions()
        {
            var questions = await _repository.GetAllQuestionsAsync();
            var questionDtos = questions.Select(question => new QuestionDto
            {
                Id = question.Id,
                UnitId = question.UnitId,
                Name = question.Name,   
                Text = question.Text,
                Type = question.Type,
                Difficulty = question.Difficulty
            }).ToList();

            return Ok(questionDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuestionDto>> GetQuestionById(int id)
        {
            var question = await _repository.GetQuestionByIdAsync(id);
            if (question == null)
            {
                return NotFound();
            }

            var questionDto = new QuestionDto
            {
                Id = question.Id,
                UnitId = question.UnitId,
                Name = question.Name,

                Text = question.Text,
                Type = question.Type,
                Difficulty = question.Difficulty
            };

            return Ok(questionDto);
        }

        [HttpGet("unit/{unitId}")]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetQuestionsByUnitId(int unitId)
        {
            var questions = await _repository.GetQuestionsByUnitIdAsync(unitId);
            var questionDtos = questions.Select(question => new QuestionDto
            {
                Id = question.Id,
                UnitId = question.UnitId,
               Name = question.Name,

                Text = question.Text,
                Type = question.Type,
                Difficulty = question.Difficulty
            }).ToList();

            return Ok(questionDtos);
        }

        [HttpPost]
        public async Task<ActionResult> AddQuestion(QuestionDto questionDto)
        {
            var question = new Question
            {
                UnitId = questionDto.UnitId,
                Name = questionDto.Name,

                Text = questionDto.Text,
                Type = questionDto.Type,
                Difficulty = questionDto.Difficulty
            };

            await _repository.AddQuestionAsync(question);

            questionDto.Id = question.Id;

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, QuestionDto questionDto)
        {
            var question=await _repository.GetQuestionByIdAsync(id);
            if (question==null)
            {
                return NotFound();
            }
            question.UnitId = questionDto.UnitId;
            question.Name = questionDto.Name; 

            question.Text = questionDto.Text;
            question.Type = questionDto.Type;
            question.Difficulty = questionDto.Difficulty;

            await _repository.UpdateQuestionAsync(question);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            await _repository.DeleteQuestionAsync(id);
            return Ok();
        }
    }
}

