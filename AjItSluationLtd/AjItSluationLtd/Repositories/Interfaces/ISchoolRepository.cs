using AjItSluationLtd.Models;

namespace AjItSluationLtd.Data.Repositories.Interfaces
{
    public interface ISchoolRepository : IGenericRepository<School>
    {
        Task<IEnumerable<School>> GetAllWithBoardAsync();
        Task<IEnumerable<School>> GetSchoolsByBoardAsync(int boardId);
        Task<School?> GetSchoolWithReportsAsync(int id);
    }
}