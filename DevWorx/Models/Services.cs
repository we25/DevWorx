using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevWorx.Models
{
    public class Services
    {
        public Guid Id { get; set; } = SequentialGuid.NewSequentialGuid(); // مفتاح فريد لكل خدمة

        [Required, MaxLength(150)]
        [Display(Name = "اسم الخدمة")]
        public string Title { get; set; }  // مثل: "التسويق الرقمي"

        [MaxLength(500)]
        [Display(Name = "وصف الخدمة")]
        public string? Description { get; set; } // مثل: "حملات إعلانية مدفوعة..."

        [Display(Name = "مسار الصورة")]
        public string? ImageUrl { get; set; } // يُخزن رابط الصورة بعد الرفع

        [NotMapped]
        [Display(Name = "صورة الخدمة للرفع")]
        public IFormFile? ImageFile { get; set; } // تُستخدم عند رفع الصورة فقط (لا تُخزن في قاعدة البيانات)

        [Display(Name = "تاريخ الإضافة")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "تاريخ التحديث")]
        public DateTime? UpdatedAt { get; set; }
    }
}
