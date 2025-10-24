using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using nvd_231230745_de01.Models;
using Microsoft
namespace nvd_231230745_de01.Controllers
{
    public class nvdHome : Controller
    {
        private readonly ILogger<nvdHome> _logger;

        public nvdHome(ILogger<nvdHome> logger)
        {
            _logger = logger;
        }

        public IActionResult NvdIndex()
        {
            return View();
        }




        public IActionResult NvdPrivacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

        public IActionResult NvdError()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult NvdContact() => View();
        private readonly ApplicationDbContext _context;

        public NvdController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hiển thị danh sách
        public async Task<IActionResult> NvdIndex()
        {
            var data = await _context.NvdComputer.ToListAsync();
            return View(data);
        }

        // Xem chi tiết
        public async Task<IActionResult> NvdDetails(int? id)
        {
            if (id == null) return NotFound();

            var nvd = await _context.NvdComputer.FirstOrDefaultAsync(m => m.NvdComId == id);
            if (nvd == null) return NotFound();

            return View(nvd);
        }

        // Thêm mới - GET
        public IActionResult NvdCreate()
        {
            return View();
        }

        // Thêm mới - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NvdCreate(NvdComputer nvd)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nvd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(NvdIndex));
            }
            return View(nvd);
        }

        // Sửa - GET
        public async Task<IActionResult> NvdEdit(int? id)
        {
            if (id == null) return NotFound();

            var nvd = await _context.NvdComputer.FindAsync(id);
            if (nvd == null) return NotFound();

            return View(nvd);
        }

        // Sửa - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NvdEdit(int id, NvdComputer nvd)
        {
            if (id != nvd.NvdComId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(nvd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(NvdIndex));
            }
            return View(nvd);
        }

        // Xóa - GET
        public async Task<IActionResult> NvdDelete(int? id)
        {
            if (id == null) return NotFound();

            var nvd = await _context.NvdComputer.FirstOrDefaultAsync(m => m.NvdComId == id);
            if (nvd == null) return NotFound();

            return View(nvd);
        }

        // Xóa - POST
        [HttpPost, ActionName("NvdDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NvdDeleteConfirmed(int id)
        {
            var nvd = await _context.NvdComputer.FindAsync(id);
            _context.NvdComputer.Remove(nvd);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(NvdIndex));
        }
    }
}
