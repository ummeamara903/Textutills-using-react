using PaperMaker.models;


namespace PaperMaker.Interface
{
    public interface IClassRepository
    {
        Task<IEnumerable<Class>> GetAllClassesAsync();
        Task<Class> GetClassByIdAsync(int id);
        Task<IEnumerable<Class>> GetClassesByDepartmentIdAsync(int departmentId);
        Task AddClassAsync(Class classEntity);
        Task UpdateClassAsync(Class classEntity);
        Task DeleteClassAsync(int id);
    }
}

