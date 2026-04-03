using Microsoft.EntityFrameworkCore;
using AjItSluationLtd.Models;
using AjItSluationLtd.Data.Repositories.Interfaces;

namespace AjItSluationLtd.Data.Repositories.Implementations
{
    public class MonthlyReportRepository : GenericRepository<MonthlyReport>, IMonthlyReportRepository
    {
        public MonthlyReportRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<MonthlyReport>> GetReportsBySchoolAsync(int schoolId)
        {
            return await _context.MonthlyReports
                .Where(r => r.SchoolId == schoolId)
                .OrderByDescending(r => r.ReportPublishedDate)
                .ToListAsync();
        }

      
        public async Task<School?> GetSchoolWithAllReportsAsync(int schoolId)
        {
            return await _context.Schools
                .Include(s => s.Board)
                .Include(s => s.MonthlyReports)       
                .FirstOrDefaultAsync(s => s.SchoolId == schoolId);
        }
    }
}