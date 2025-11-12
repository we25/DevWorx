using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevWorx.Models
{
    public class Packages
    {
        public Guid Id { get; set; } = SequentialGuid.NewSequentialGuid();

        [Required, MaxLength(150)]
        [Display(Name = "اسم الباقة")]
        public string Title { get; set; }

        [MaxLength(1000)]
        [Display(Name = "وصف الباقة")]
        public string? Description { get; set; }

        [Display(Name = "السعر الحالي")]
        [Range(0, double.MaxValue, ErrorMessage = "الرجاء إدخال سعر صحيح")]
        public double CurrentPrice { get; set; }

        [Display(Name = "السعر القديم")]
        [Range(0, double.MaxValue, ErrorMessage = "الرجاء إدخال سعر صحيح")]
        public double? OldPrice { get; set; }

        [Display(Name = "تاريخ الإضافة")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "تاريخ التحديث")]
        public DateTime? UpdatedAt { get; set; }
    }
}
