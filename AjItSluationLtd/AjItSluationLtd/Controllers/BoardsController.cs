using AjItSluationLtd.Data.Repositories.Interfaces;
using AjItSluationLtd.Models;
using Microsoft.AspNetCore.Mvc;


namespace Practic1.Controllers
{
    public class BoardsController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BoardsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //    INDEX  
        public async Task<IActionResult> Index()
        {
            var boards = await _unitOfWork.Boards.GetAllAsync();
            return View(boards);
        }

        //  DETAILS 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var board = await _unitOfWork.Boards.GetBoardWithSchoolsAsync(id.Value);

            if (board == null) return NotFound();

            return View(board);
        }

        //  CREATE 
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Board board)
        {
            if (ModelState.IsValid)
            {
                await _unitOfWork.Boards.AddAsync(board);
                await _unitOfWork.SaveAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(board);
        }

        //  EDIT 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var board = await _unitOfWork.Boards.GetByIdAsync(id.Value);
            if (board == null) return NotFound();

            return View(board);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Board board)
        {
            if (id != board.BoardId) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _unitOfWork.Boards.GetByIdAsync(id);
                if (existing == null) return NotFound();

                _unitOfWork.Boards.Update(board);
                await _unitOfWork.SaveAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(board);
        }

        //    DELETE 
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var board = await _unitOfWork.Boards.GetBoardWithSchoolsAsync(id.Value);
            if (board == null) return NotFound();

            return View(board);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var board = await _unitOfWork.Boards.GetByIdAsync(id);
            if (board != null)
            {
                _unitOfWork.Boards.Delete(board);
                await _unitOfWork.SaveAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}