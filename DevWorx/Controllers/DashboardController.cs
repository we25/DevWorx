using DevWorx.Data;
using DevWorx.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevWorx.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {

        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Dashboard
        public async Task<IActionResult> Index()
        {
            // إحصائيات بسيطة: عدد الخدمات، عدد الباقات
            var servicesCount = await _context.Services.CountAsync();
            var packagesCount = await _context.Packages.CountAsync();

            // يمكنك إضافة إحصائيات أخرى لاحقًا (مثل آخر الإضافات، المستخدمون...).
            ViewData["ServicesCount"] = servicesCount;
            ViewData["PackagesCount"] = packagesCount;

            return View();
        }

        // هذه الدوال تعيد توجيه إلى Controllers الأصلية لتجنّب التكرار
        public IActionResult Services()
        {
            return RedirectToAction("Index", "Services");
        }

        public IActionResult ServicesCreate()
        {
            return RedirectToAction("Create", "Services");
        }

        public IActionResult Packages()
        {
            return RedirectToAction("Index", "Packages");
        }

        public IActionResult PackagesCreate()
        {
            return RedirectToAction("Create", "Packages");
        }

    }
}
