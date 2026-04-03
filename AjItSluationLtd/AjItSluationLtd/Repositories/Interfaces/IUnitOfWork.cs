namespace AjItSluationLtd.Data.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBoardRepository Boards { get; }
        ISchoolRepository Schools { get; }
        IMonthlyReportRepository MonthlyReports { get; }

        Task<int> SaveAsync();
    }
}