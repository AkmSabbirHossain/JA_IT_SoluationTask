using AjItSluationLtd.Models;

namespace AjItSluationLtd.Data.Repositories.Interfaces
{
    public interface IMonthlyReportRepository : IGenericRepository<MonthlyReport>
    {
        Task<IEnumerable<MonthlyReport>> GetReportsBySchoolAsync(int schoolId);
        Task<School?> GetSchoolWithAllReportsAsync(int schoolId);
    }
}