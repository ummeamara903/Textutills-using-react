using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaperMaker.Dto;

using PaperMaker.Interface;
using PaperMaker.models;


namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IBranchRepository _repository;

        public BranchController(IBranchRepository branchRepository)
        {
            _repository = branchRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BranchDto>>> GetBranches()
        {
            var branches = await _repository.GetAllBranchesAsync();
            var branchDtos= branches.Select(branch => new BranchDto
            {
                Id = branch.Id,
                OrganizationId = branch.OrganizationId,
                Name = branch.Name,
                Location = branch.Location
            }).ToList();

            return Ok(branchDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BranchDto>> GetBranch(int id)
        {
            var branch = await _repository.GetBranchByIdAsync(id);
            if (branch == null)
            {
                return NotFound();
            }

            var branchDto = new BranchDto
            {
                Id = branch.Id,
                OrganizationId = branch.OrganizationId,
                Name = branch.Name,
                Location = branch.Location
            };

            return Ok(branchDto);
        }

        [HttpGet("organization/{organizationId}")]
        public async Task<ActionResult<IEnumerable<BranchDto>>> GetBranchesByOrganizationId(int organizationId)
        {
            var branches = await _repository.GetBranchesByOrganizationIdAsync(organizationId);
            var branchDtos = branches.Select(branch => new BranchDto
            {
                Id = branch.Id,
                OrganizationId = branch.OrganizationId,
                Name = branch.Name,
                Location = branch.Location
            }).ToList();

            return Ok(branchDtos);
        }
        
        [HttpGet("ByOrganization/{organizationId}")]
        public async Task<IActionResult> GetBranchesByOrganization(int organizationId)
        {
            var branches = await _repository.GetAllBranchesAsync();
            var filteredBranches = branches.Where(b => b.OrganizationId == organizationId).ToList();

            if (filteredBranches == null || filteredBranches.Count == 0)
            {
                return NotFound();
            }

            return Ok(filteredBranches);
        }


        [HttpPost]
        //public async Task<ActionResult> AddBranch(BranchDto branchDto)
        public async Task<ActionResult<BranchDto>> CreateBranch(BranchDto branchDto)
        {
            var branch = new Branch
            {
                OrganizationId = branchDto.OrganizationId,
                Name = branchDto.Name,
                Location = branchDto.Location
            };

            await _repository.AddBranchAsync(branch);

            branchDto.Id = branch.Id;

            return Ok();
        }
        /*
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBranch(int id, BranchDto branchDto)
        {
            // Validate the input BranchDto
            if (branchDto == null)
            {
                return BadRequest("Branch data is required.");
            }

            // Retrieve the branch by ID
            var branch = await _repository.GetBranchByIdAsync(id);
            if (branch == null)
            {
                return NotFound();
            }

            // Update branch properties
            branch.OrganizationId = branchDto.OrganizationId;
            branch.Name = branchDto.Name;
            branch.Location = branchDto.Location;

            try
            {
                // Attempt to update the branch
                await _repository.UpdateBranchAsync(branch);
            }
            catch (Exception ex)
            {
                // Log the exception details for further investigation
                // You can use a logging framework like Serilog, NLog, or built-in logging
                Console.Error.WriteLine($"Error updating branch with ID {id}: {ex.Message}");
                return StatusCode(500, "An error occurred while updating the branch.");
            }

            // Return OK status if update is successful
            return Ok();
        }*/

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBranch(int id, BranchDto branchDto)
        {
            var branch = await _repository.GetBranchByIdAsync(id);
            if (branch == null)
            {
                return NotFound();
            }
            branch.OrganizationId = branchDto.OrganizationId;
            branch.Name = branchDto.Name;
            branch.Location = branchDto.Location;

            await _repository.UpdateBranchAsync(branch);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBranch(int id)
        {

            var branch = await _repository.GetBranchByIdAsync(id);
            if (branch == null)
            {
                return NotFound();
            }
            await _repository.DeleteBranchAsync(id);
            return Ok();
        }
    }
}

