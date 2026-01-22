using PaperMaker.models;


namespace PaperMaker.Interface
{
    public interface IBranchRepository
    {
        Task<IEnumerable<Branch>> GetAllBranchesAsync();
        Task<Branch> GetBranchByIdAsync(int id);
        Task<IEnumerable<Branch>> GetBranchesByOrganizationIdAsync(int organizationId);
        Task AddBranchAsync(Branch branch);
        Task UpdateBranchAsync(Branch branch);
        Task DeleteBranchAsync(int id);
    }
}

