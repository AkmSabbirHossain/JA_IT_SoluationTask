using AjItSluationLtd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;

public class ReportsController : Controller
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    // HTML View 
    public IActionResult MonthlyReport(DateTime? startDate, DateTime? endDate)
    {
        var reports = GetMonthlyReports(startDate, endDate);
        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;
        return View(reports);
    }

    // PDF Download 
    public IActionResult MonthlyReportPdf(DateTime? startDate, DateTime? endDate)
    {
        var reports = GetMonthlyReports(startDate, endDate);
        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;

        return new ViewAsPdf("MonthlyReportPdf", reports)
        {
            FileName = $"MonthlyReport_{DateTime.Now:yyyyMMdd}.pdf",
            PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
            PageSize = Rotativa.AspNetCore.Options.Size.A4,
            PageMargins = new Rotativa.AspNetCore.Options.Margins(10, 10, 10, 10)
        };
    }

    private List<MonthlyReport> GetMonthlyReports(DateTime? startDate, DateTime? endDate)
    {
        var query = _context.MonthlyReports
            .Include(m => m.School)
            .ThenInclude(s => s.Board)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(m => m.ReportPublishedDate >= DateOnly.FromDateTime(startDate.Value));

        if (endDate.HasValue)
            query = query.Where(m => m.ReportPublishedDate <= DateOnly.FromDateTime(endDate.Value));

        return query.OrderByDescending(m => m.ReportPublishedDate).ToList();
    }
}