using PaperMaker.models;

namespace PaperMaker.Interface
{
    public interface IUnitRepository
    {
        Task<IEnumerable<Unit>> GetAllUnitsAsync();
        Task<Unit> GetUnitByIdAsync(int id);
        Task<IEnumerable<Unit>> GetUnitsBySubjectIdAsync(int subjectId);
        Task AddUnitAsync(Unit unit);
        Task UpdateUnitAsync(Unit unit);
        Task DeleteUnitAsync(int id);
    }
}

