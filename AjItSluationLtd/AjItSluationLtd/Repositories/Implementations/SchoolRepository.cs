using Microsoft.EntityFrameworkCore;
using AjItSluationLtd.Models;
using AjItSluationLtd.Data.Repositories.Interfaces;

namespace AjItSluationLtd.Data.Repositories.Implementations
{
    public class SchoolRepository : GenericRepository<School>, ISchoolRepository
    {
        public SchoolRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<School>> GetSchoolsByBoardAsync(int boardId)
        {
            return await _context.Schools
                .Where(s => s.BoardId == boardId)
                .Include(s => s.Board)
                .ToListAsync();
        }

        public async Task<School?> GetSchoolWithReportsAsync(int id)
        {
            return await _context.Schools
                .Include(s => s.Board)
                .Include(s => s.MonthlyReports)   
                .FirstOrDefaultAsync(s => s.SchoolId == id);
        }
        public async Task<IEnumerable<School>> GetAllWithBoardAsync()
        {
            return await _context.Schools
                .Include(s => s.Board)
                .ToListAsync();  
        }
    }
}