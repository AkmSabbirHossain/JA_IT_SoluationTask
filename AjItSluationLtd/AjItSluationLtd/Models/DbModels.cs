using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;
namespace AjItSluationLtd.Models
{
    public class Board
    {
        [Key]
        public int BoardId { get; set; }
        public string BoardName { get; set; } = null!;
        public List<School> Schools { get; set; } = new List<School>();
    }
    public class School
    {
        [Key]
        public int SchoolId { get; set; }
        [ForeignKey("Board")]
        [Display(Name = "Board Name")]
        public int BoardId { get; set; }
        public Board? Board { get; set; }
        [Display(Name = "School Name")]
        public string SchoolName { get; set; } = null!;
        public string Location { get; set; } = null!;
        [DataType(DataType.Date)]
        public DateOnly Established { get; set; }
        [Display(Name = "Total Students")]
        public int TotalStudent { get; set; }
        [DisplayFormat(DataFormatString = "{0} %")]
        public decimal PassingRate { get; set; }
        public bool IsFamous { get; set; }
        public string? Picture { get; set; }
        public List<MonthlyReport> MonthlyReports { get; set; } = new List<MonthlyReport>();
    }
    public class MonthlyReport
    {
        [Key]
        public int ReportId { get; set; }
        [Display(Name = "Monthly Revenue")]
        public int MonthlyRevenue { get; set; }
        [Display(Name = "Monthly Expense")]
        public int MonthlyExpense { get; set; }
        [DataType(DataType.Date),Display(Name = "Published Date")]
        public DateOnly ReportPublishedDate { get; set; }
        [ForeignKey("School")]
        public int SchoolId { get; set; }
        public School? School { get; set; }
    }
  
}
