using DevWorx.Data;
using DevWorx.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevWorx.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ServicesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ عرض جميع الخدمات
        public async Task<IActionResult> Index()
        {
            var services = await _context.Services.ToListAsync();
            return View(services);
        }

        [AllowAnonymous]
        // ✅ عرض تفاصيل خدمة معينة
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();

            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return NotFound();

            return View(service);
        }

        // ✅ صفحة إنشاء خدمة جديدة
        public IActionResult Create()
        {
            return View();
        }

        // ✅ حفظ خدمة جديدة مع رفع الصورة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Services service)
        {
            if (!ModelState.IsValid)
                return View(service);

            // معالجة رفع الصورة
            if (service.ImageFile != null && service.ImageFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "ServicesImages");
                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(service.ImageFile.FileName);
                string filePath = Path.Combine(folder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await service.ImageFile.CopyToAsync(stream);
                }

                service.ImageUrl = $"ServicesImages/{uniqueFileName}";
            }

            service.Id = Guid.NewGuid();
            service.CreatedAt = DateTime.UtcNow;

            _context.Add(service);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ✅ صفحة تعديل خدمة
        public async Task<IActionResult> Edit(Guid id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            return View(service);
        }

        // ✅ حفظ التعديل مع إمكانية استبدال الصورة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Services formModel)
        {
            if (id != formModel.Id) return NotFound();

            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();

            if (!ModelState.IsValid)
                return View(service);

            // تحديث البيانات الأساسية
            service.Title = formModel.Title;
            service.Description = formModel.Description;
            service.UpdatedAt = DateTime.UtcNow;

            // إذا تم رفع صورة جديدة
            if (formModel.ImageFile != null && formModel.ImageFile.Length > 0)
            {
                // حذف الصورة القديمة
                if (!string.IsNullOrWhiteSpace(service.ImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, service.ImageUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string folder = Path.Combine(_env.WebRootPath, "ServicesImages");
                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(formModel.ImageFile.FileName);
                string filePath = Path.Combine(folder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await formModel.ImageFile.CopyToAsync(stream);
                }

                service.ImageUrl = $"ServicesImages/{uniqueFileName}";
            }

            _context.Update(service);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ✅ تأكيد الحذف
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return NotFound();

            return View(service);
        }

        // ✅ تنفيذ الحذف
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                // حذف الصورة من السيرفر
                if (!string.IsNullOrWhiteSpace(service.ImageUrl))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, service.ImageUrl.Replace("/", Path.DirectorySeparatorChar.ToString()));
                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
