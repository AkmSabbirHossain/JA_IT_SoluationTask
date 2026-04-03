using Microsoft.EntityFrameworkCore;
using AjItSluationLtd.Models;
using AjItSluationLtd.Data.Repositories.Interfaces;

namespace AjItSluationLtd.Data.Repositories.Implementations
{
    public class BoardRepository : GenericRepository<Board>, IBoardRepository
    {
        public BoardRepository(AppDbContext context) : base(context) { }

        public async Task<Board?> GetBoardWithSchoolsAsync(int id)
        {
            return await _context.Boards
                .Include(b => b.Schools)
                .FirstOrDefaultAsync(b => b.BoardId == id);
        }
    }
}