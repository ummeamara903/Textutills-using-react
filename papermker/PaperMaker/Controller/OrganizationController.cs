
using Microsoft.AspNetCore.Mvc;
using PaperMaker.Interface;
using PaperMaker.models;

using PaperMaker.Dto;

namespace PaperMaker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationRepository _repository;

        public OrganizationController(IOrganizationRepository organizationRepository)
        {
            _repository = organizationRepository;
        }

        // GET: api/Organization
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrganizationDto>>> GetOrganizations()
        {
            var organizations = await _repository.GetAllOrganizationsAsync();
            var organizationDtos = organizations.Select(org => new OrganizationDto
            {
                Id = org.Id,
                Name = org.Name,
                Address = org.Address,
                ContactInfo = org.ContactInfo
            }).ToList();

            return Ok(organizationDtos);
        }

        // GET: api/Organization/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrganizationDto>> GetOrganizationById(int id)
        {
            var organization = await _repository.GetOrganizationByIdAsync(id);
            if (organization == null)
            {
                return NotFound();
            }

            var organizationDto = new OrganizationDto
            {
                Id = organization.Id,
                Name = organization.Name,
                Address = organization.Address,
                ContactInfo = organization.ContactInfo
            };
          

            return Ok(organizationDto);
        }

        // POST: api/Organization
        [HttpPost]
        public async Task<ActionResult<OrganizationDto>> AddOrganization(OrganizationDto organizationDto)
        {
            var organization = new Organization
            {
                Name = organizationDto.Name,
                Address = organizationDto.Address,
                ContactInfo = organizationDto.ContactInfo
            };

            await _repository.AddOrganizationAsync(organization);

            organizationDto.Id = organization.Id; // Ensure the Id is set after creation
            return Ok();
            //return CreatedAtAction(nameof(GetOrganization), new { id = organization.Id }, organizationDto);
        }


        // PUT: api/Organization/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganization(int id, OrganizationDto organizationDto)
        {
            var organization = await _repository.GetOrganizationByIdAsync(id);
            if (organization == null)
            {
                return NotFound();
            }

            organization.Name = organizationDto.Name;
            organization.Address = organizationDto.Address;
            organization.ContactInfo = organizationDto.ContactInfo;

            await _repository.UpdateOrganizationAsync(organization);

            return Ok();
        }

        // DELETE: api/Organization/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganization(int id)
        {
            var organization = await _repository.GetOrganizationByIdAsync(id);
            if (organization == null)
            {
                return NotFound();
            }

            await _repository.DeleteOrganizationAsync(id);

            return Ok();
        }
       
        [HttpGet("Details/{id}")]
        public async Task<ActionResult<OrganizationDto>> GetOrganizationDetails(int id)
        {
            var organization = await _repository.GetOrganizationDetailsAsync(id);
            if (organization == null)
            {
                return NotFound();
            }
           // return Ok(organization);
            return Ok(organization);
        }



    }
}
