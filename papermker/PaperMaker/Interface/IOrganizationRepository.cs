using PaperMaker.models;

namespace PaperMaker.Interface
{
    public interface IOrganizationRepository
    {
        Task <Organization> GetOrganizationDetailsAsync(int id);
        Task<IEnumerable<Organization>> GetAllOrganizationsAsync();
        Task<Organization> GetOrganizationByIdAsync(int id);
        Task AddOrganizationAsync(Organization organization);
        Task UpdateOrganizationAsync(Organization organization);
        Task DeleteOrganizationAsync(int id);
    }
}
