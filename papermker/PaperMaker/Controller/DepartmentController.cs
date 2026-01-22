using Microsoft.AspNetCore.Mvc;
using PaperMaker.Dto;

using PaperMaker.Interface;
using PaperMaker.models;


namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentController(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAllDepartments()
        {
            var departments = await _repository.GetAllDepartmentsAsync();
            var departmentDtos = departments.Select(department => new DepartmentDto
            {
                Id = department.Id,
                BranchId = department.BranchId,
                Name = department.Name
            }).ToList();

            return Ok(departmentDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartmentById(int id)
        {
            var department = await _repository.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            var departmentDto = new DepartmentDto
            {
                Id = department.Id,
                BranchId = department.BranchId,
                Name = department.Name
            };

            return Ok(departmentDto);
        }

        [HttpGet("branch/{branchId}")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartmentsByBranchId(int branchId)
        {
            var departments = await _repository.GetDepartmentsByBranchIdAsync(branchId);
            var departmentDtos = departments.Select(department => new DepartmentDto
            {
                Id = department.Id,
                BranchId = department.BranchId,
                Name = department.Name
            }).ToList();

            return Ok(departmentDtos);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment(DepartmentDto departmentDto)
        {
            var department = new Department
            {
                BranchId = departmentDto.BranchId,
                Name = departmentDto.Name
            };

            await _repository.AddDepartmentAsync(department);

            departmentDto.Id = department.Id;

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, DepartmentDto departmentDto)
        {
            var department=await _repository.GetDepartmentByIdAsync(id);
            if (department ==null)
            {
                return NotFound();
            }
            department.BranchId = departmentDto.BranchId;
            department.Name = departmentDto.Name;
            await _repository.UpdateDepartmentAsync(department);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            await _repository.DeleteDepartmentAsync(id);
            return Ok();
        }
    }
}

