using AjItSluationLtd.Data.Repositories.Interfaces;
using AjItSluationLtd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;

namespace Practic1.Controllers
{
    public class SchoolsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public SchoolsController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

       
        private async Task BoardDropDown(int? selectedId = null)
        {
            var boards = await _unitOfWork.Boards.GetAllAsync();
            ViewBag.BoardDropDown = new SelectList(boards, "BoardId", "BoardName", selectedId);
        }

        // -- INDEX 
        public async Task<IActionResult> Index()
        {
            var schools = await _unitOfWork.Schools.GetAllWithBoardAsync();
            return View(schools);
        }

        // CREATE 
        public async Task<IActionResult> Create()
        {
            await BoardDropDown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(School school, IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null)
                {
                    school.Picture = await SavePictureFile(ImageFile);
                }

                await _unitOfWork.Schools.AddAsync(school);
                await _unitOfWork.SaveAsync();

                return RedirectToAction(nameof(Index));
            }

            await BoardDropDown(school.BoardId);
            return View(school);
        }

        //  EDIT 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var school = await _unitOfWork.Schools.GetSchoolWithReportsAsync(id.Value);
            if (school == null) return NotFound();

            await BoardDropDown(school.BoardId);
            return View(school);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, School school, IFormFile? ImageFile)
        {
            if (id != school.SchoolId) return NotFound();

            if (!ModelState.IsValid)
            {
                await BoardDropDown(school.BoardId);

                var temp = await _unitOfWork.Schools.GetSchoolWithReportsAsync(id);
                school.MonthlyReports = temp?.MonthlyReports ?? new List<MonthlyReport>();

                return View(school);
            }

            try
            {
                var existing = await _unitOfWork.Schools.GetSchoolWithReportsAsync(id);
                if (existing == null) return NotFound();

                
                existing.BoardId = school.BoardId;
                existing.SchoolName = school.SchoolName;
                existing.Location = school.Location;
                existing.Established = school.Established;
                existing.TotalStudent = school.TotalStudent;
                existing.PassingRate = school.PassingRate;
                existing.IsFamous = school.IsFamous;
                if (ImageFile != null)
                {
                    // -- Delete old picture
                    if (!string.IsNullOrEmpty(existing.Picture))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, "uploads", existing.Picture);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    existing.Picture = await SavePictureFile(ImageFile);
                }

                
                if (school.MonthlyReports != null)
                {
                 
                    existing.MonthlyReports.Clear();

                    foreach (var report in school.MonthlyReports)
                    {
                        existing.MonthlyReports.Add(new MonthlyReport
                        {
                            ReportId = report.ReportId,
                            SchoolId = existing.SchoolId,
                            MonthlyRevenue = report.MonthlyRevenue,
                            MonthlyExpense = report.MonthlyExpense,
                            ReportPublishedDate = report.ReportPublishedDate
                        });
                    }
                }

                _unitOfWork.Schools.Update(existing);
                await _unitOfWork.SaveAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating school: {ex.Message}");
                await BoardDropDown(school.BoardId);
                return View(school);
            }
        }

        //  DETAILS 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var school = await _unitOfWork.Schools.GetSchoolWithReportsAsync(id.Value);
            if (school == null) return NotFound();

            return View(school);
        }

        //  DELETE 
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var school = await _unitOfWork.Schools.GetSchoolWithReportsAsync(id.Value);
            if (school == null) return NotFound();

            return View(school);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var school = await _unitOfWork.Schools.GetByIdAsync(id);
                if (school != null)
                {
                    
                    if (!string.IsNullOrEmpty(school.Picture))
                    {
                        var imagePath = Path.Combine(_env.WebRootPath, "uploads", school.Picture);
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }

                    _unitOfWork.Schools.Delete(school);
                    await _unitOfWork.SaveAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting school: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }


        //  Picture helper 
        private async Task<string> SavePictureFile(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var uploads = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploads))
            {
                Directory.CreateDirectory(uploads);
            }

            var filePath = Path.Combine(uploads, fileName);

            await using var stream = System.IO.File.Create(filePath);
            await file.CopyToAsync(stream);

            return fileName;
        }
    }
}