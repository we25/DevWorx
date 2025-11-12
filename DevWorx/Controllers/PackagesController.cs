using DevWorx.Data;
using DevWorx.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevWorx.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PackagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PackagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ عرض جميع الباقات
        public async Task<IActionResult> Index()
        {
            var packages = await _context.Packages.ToListAsync();
            return View(packages);
        }

        [AllowAnonymous]
        // ✅ عرض تفاصيل باقة معينة
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
                return NotFound();

            var package = await _context.Packages.FirstOrDefaultAsync(p => p.Id == id);
            if (package == null)
                return NotFound();

            return View(package);
        }

        // ✅ صفحة إنشاء باقة جديدة
        public IActionResult Create()
        {
            return View();
        }

        // ✅ حفظ باقة جديدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Packages package)
        {
            if (!ModelState.IsValid)
                return View(package);

            package.Id = Guid.NewGuid();
            package.CreatedAt = DateTime.UtcNow;

            _context.Add(package);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ✅ صفحة تعديل باقة
        public async Task<IActionResult> Edit(Guid id)
        {
            var package = await _context.Packages.FindAsync(id);
            if (package == null)
                return NotFound();

            return View(package);
        }

        // ✅ حفظ التعديلات على باقة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Packages formModel)
        {
            if (id != formModel.Id)
                return NotFound();

            var package = await _context.Packages.FindAsync(id);
            if (package == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(formModel);

            // تحديث البيانات الأساسية
            package.Title = formModel.Title;
            package.Description = formModel.Description;
            package.OldPrice = formModel.OldPrice;
            package.CurrentPrice = formModel.CurrentPrice;
            package.UpdatedAt = DateTime.UtcNow;

            _context.Update(package);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ✅ تأكيد الحذف
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
                return NotFound();

            var package = await _context.Packages.FirstOrDefaultAsync(p => p.Id == id);
            if (package == null)
                return NotFound();

            return View(package);
        }

        // ✅ تنفيذ الحذف
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var package = await _context.Packages.FindAsync(id);
            if (package != null)
            {
                _context.Packages.Remove(package);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
