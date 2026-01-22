using Microsoft.AspNetCore.Mvc;
using PaperMaker.Dto;
using PaperMaker.Interface;
using PaperMaker.models;


namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectRepository _repository;

        public SubjectController(ISubjectRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAllSubjects()
        {
            var subjects = await _repository.GetAllSubjectsAsync();
            var subjectDtos = subjects.Select(subject => new SubjectDto
            {
                Id = subject.Id,
                ClassId = subject.ClassId,
                Name = subject.Name
            }).ToList();

            return Ok(subjectDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectDto>> GetSubjectById(int id)
        {
            var subject = await _repository.GetSubjectByIdAsync(id);
            if (subject == null)
            {
                return NotFound();
            }

            var subjectDto = new SubjectDto
            {
                Id = subject.Id,
                ClassId = subject.ClassId,
                Name = subject.Name
            };

            return Ok(subjectDto);
        }

        [HttpGet("class/{classId}")]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetSubjectsByClassId(int classId)
        {
            var subjects = await _repository.GetSubjectsByClassIdAsync(classId);
            var subjectDtos = subjects.Select(subject => new SubjectDto
            {
                Id = subject.Id,
                ClassId = subject.ClassId,
                Name = subject.Name
            }).ToList();

            return Ok(subjectDtos);
        }

        [HttpPost]
        public async Task<ActionResult> AddSubject(SubjectDto subjectDto)
        {
            var subject = new Subject
            {
                ClassId = subjectDto.ClassId,
                Name = subjectDto.Name
            };

            await _repository.AddSubjectAsync(subject);

            subjectDto.Id = subject.Id;

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(int id, SubjectDto subjectDto)
        {
            var subject = await _repository.GetSubjectByIdAsync(id);
            if (subject==null)
            {
                return NotFound();
            }


            subject.ClassId = subjectDto.ClassId;
                subject.Name = subjectDto.Name;

            await _repository.UpdateSubjectAsync(subject);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSubject(int id)
        {
            await _repository.DeleteSubjectAsync(id);
            return Ok();
        }
    }
}

