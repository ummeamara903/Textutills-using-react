
using Microsoft.EntityFrameworkCore;
using PaperMaker.Dto;
using PaperMaker.Interface;
using PaperMaker.models;
using PaperMaker.MyDb;


namespace PaperMaker.Repository
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly DataContext _context;

        public OrganizationRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Organization>> GetAllOrganizationsAsync()
        {
            return await _context.Organizations.ToListAsync();
        }   

        public async Task<Organization> GetOrganizationByIdAsync(int id)
        {
            return await _context.Organizations.FindAsync(id);
        }

        public async Task AddOrganizationAsync(Organization organization)
        {
            await _context.Organizations.AddAsync(organization);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateOrganizationAsync(Organization organization)
        {
            _context.Entry(organization).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrganizationAsync(int id)
        {
            var organization = await _context.Organizations.FindAsync(id);
            if (organization != null)
            {
                _context.Organizations.Remove(organization);
                await _context.SaveChangesAsync();
            }
        }

public async Task<Organization> GetOrganizationDetailsAsync(int id)
{
    var organizationdetails = await _context.Organizations
        .Include(o => o.Branches)
            .ThenInclude(b => b.Departments)
                .ThenInclude(d => d.Classes)
                    .ThenInclude(c => c.Subjects)
                        .ThenInclude(s => s.Units)
                            .ThenInclude(u => u.Questions)

       .Select(o => new OrganizationDto
       {
           Id = o.Id,
           Name = o.Name,
           Address = o.Address,
           ContactInfo = o.ContactInfo,
           BranchCount = o.Branches.Count,
           DepartmentCount = o.Branches.Sum(b => b.Departments.Count),
           ClassCount = o.Branches.Sum(b => b.Departments.Sum(d => d.Classes.Count)),
           SubjectCount = o.Branches.Sum(b => b.Departments.Sum(d => d.Classes.Sum(c => c.Subjects.Count))),
           UnitCount = o.Branches.Sum(b => b.Departments.Sum(d => d.Classes.Sum(c => c.Subjects.Sum(s => s.Units.Count)))),
           QuestionCount = o.Branches.Sum(b => b.Departments.Sum(d => d.Classes.Sum(c => c.Subjects.Sum(s => s.Units.Sum(u => u.Questions.Count)))))
       })
        .FirstOrDefaultAsync();

            return organizationdetails;
        }


    }
}

