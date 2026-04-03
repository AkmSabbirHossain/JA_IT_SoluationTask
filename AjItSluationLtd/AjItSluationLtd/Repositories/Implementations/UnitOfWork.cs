using AjItSluationLtd.Data.Repositories.Interfaces;
using AjItSluationLtd.Models;

namespace AjItSluationLtd.Data.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IBoardRepository Boards { get; private set; }
        public ISchoolRepository Schools { get; private set; }
        public IMonthlyReportRepository MonthlyReports { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Boards = new BoardRepository(_context);
            Schools = new SchoolRepository(_context);
            MonthlyReports = new MonthlyReportRepository(_context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}