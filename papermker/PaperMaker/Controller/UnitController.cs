using Microsoft.AspNetCore.Mvc;
using PaperMaker.Dto;

using PaperMaker.Interface;
using PaperMaker.models;


namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly IUnitRepository _repository;

        public UnitController(IUnitRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitDto>>> GetAllUnits()
        {
            var units = await _repository.GetAllUnitsAsync();
            var unitDtos = units.Select(unit => new UnitDto
            {
                Id = unit.Id,
                SubjectId = unit.SubjectId,
                Name = unit.Name,
                Description = unit.Description
            }).ToList();

            return Ok(unitDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UnitDto>> GetUnitById(int id)
        {
            var unit = await _repository.GetUnitByIdAsync(id);
            if (unit == null)
            {
                return NotFound();
            }

            var unitDto = new UnitDto
            {
                Id = unit.Id,
                SubjectId = unit.SubjectId,
                Name = unit.Name,
                Description = unit.Description
            };

            return Ok(unitDto);
        }

        [HttpGet("subject/{subjectId}")]
        public async Task<ActionResult<IEnumerable<UnitDto>>> GetUnitsBySubjectId(int subjectId)
        {
            var units = await _repository.GetUnitsBySubjectIdAsync(subjectId);
            var unitDtos = units.Select(unit => new UnitDto
            {
                Id = unit.Id,
                SubjectId = unit.SubjectId,
                Name = unit.Name,
                Description = unit.Description
            }).ToList();

            return Ok(unitDtos);
        }

        [HttpPost]
        public async Task<ActionResult> AddUnit(UnitDto unitDto)
        {
            var unit = new Unit
            {
                SubjectId = unitDto.SubjectId,
                Name = unitDto.Name,
                Description = unitDto.Description
            };

            await _repository.AddUnitAsync(unit);

            unitDto.Id = unit.Id;

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUnit(int id, UnitDto unitDto)
        {
            var unit = await _repository.GetUnitByIdAsync(id);
            if (unit == null)
            {
                return NotFound();
            }
          
            unit.SubjectId = unitDto.SubjectId;
            unit.Name = unitDto.Name;
            unit.Description = unitDto.Description;
           
            await _repository.UpdateUnitAsync(unit);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUnit(int id)
        {
            await _repository.DeleteUnitAsync(id);
            return Ok();
        }
    }
}

