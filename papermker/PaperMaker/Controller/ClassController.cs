using Microsoft.AspNetCore.Mvc;
using PaperMaker.Dto;
using PaperMaker.Interface;
using PaperMaker.models;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassRepository _repository;

        public ClassController(IClassRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClassDto>>> GetAllClasses()
        {
            var classes = await _repository.GetAllClassesAsync();
            var classDtos = classes.Select(c => new ClassDto
            {
                Id = c.Id,
                DepartmentId = c.DepartmentId,
                Name = c.Name,
                Year = c.Year
            }).ToList();

            return Ok(classDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClassDto>> GetClassById(int id)
        {
            var classE = await _repository.GetClassByIdAsync(id);
            if (classE == null)
            {
                return NotFound();
            }

            var classDto = new ClassDto
            {
                Id = classE.Id,
                DepartmentId = classE.DepartmentId,
                Name = classE.Name,
                Year = classE.Year
            };

            return Ok(classDto);
        }

        [HttpGet("department/{departmentId}")]
        public async Task<ActionResult<IEnumerable<ClassDto>>> GetClassesByDepartmentId(int departmentId)
        {
            var classes = await _repository.GetClassesByDepartmentIdAsync(departmentId);
            var classDtos = classes.Select(c => new ClassDto
            {
                Id = c.Id,
                DepartmentId = c.DepartmentId,
                Name = c.Name,
                Year = c.Year
            }).ToList();

            return Ok(classDtos);
        }

        [HttpPost]
        public async Task<ActionResult> AddClass(ClassDto classDto)
        {
            var classE = new Class
            {
                DepartmentId = classDto.DepartmentId,
                Name = classDto.Name,
                Year = classDto.Year
            };

            await _repository.AddClassAsync(classE);

            classDto.Id = classE.Id;

            return Ok(classDto); // Return the created object with the ID for clarity
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClass(int id, ClassDto classDto)
        {
            var classE = await _repository.GetClassByIdAsync(id);
            if (classE == null)
            {
                return NotFound();
            }

            classE.DepartmentId = classDto.DepartmentId;
            classE.Name = classDto.Name;
            classE.Year = classDto.Year;

            await _repository.UpdateClassAsync(classE); // Pass the updated entity

            return Ok(classDto); // Return the updated object for confirmation
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteClass(int id)
        {
            var classE = await _repository.GetClassByIdAsync(id);
            if (classE == null)
            {
                return NotFound();
            }

            await _repository.DeleteClassAsync(id);
            return Ok();
        }
    }
}
