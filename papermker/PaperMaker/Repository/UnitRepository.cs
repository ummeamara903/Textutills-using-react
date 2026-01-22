using Microsoft.EntityFrameworkCore;
using PaperMaker.Interface;
using PaperMaker.models;
using PaperMaker.MyDb;


namespace PaperMaker.Repository
{
    public class UnitRepository : IUnitRepository
    {
        private readonly DataContext _context;

        public UnitRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Unit>> GetAllUnitsAsync()
        {
            return await _context.Units.ToListAsync();
        }

        public async Task<Unit> GetUnitByIdAsync(int id)
        {
            return await _context.Units.FindAsync(id);
        }

        public async Task<IEnumerable<Unit>> GetUnitsBySubjectIdAsync(int subjectId)
        {
            return await _context.Units
                                 .Where(u => u.SubjectId == subjectId)
                                 .ToListAsync();
        }

        public async Task AddUnitAsync(Unit unit)
        {
            await _context.Units.AddAsync(unit);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUnitAsync(Unit unit)
        {
            _context.Entry(unit).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUnitAsync(int id)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit != null)
            {
                _context.Units.Remove(unit);
                await _context.SaveChangesAsync();
            }
        }
    }
}

