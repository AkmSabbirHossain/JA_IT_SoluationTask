using AjItSluationLtd.Models;

namespace AjItSluationLtd.Data.Repositories.Interfaces
{
    public interface IBoardRepository : IGenericRepository<Board>
    {
        Task<Board?> GetBoardWithSchoolsAsync(int id);
    }
}