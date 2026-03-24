using System.ComponentModel.DataAnnotations;

namespace Webthoitrang_2485.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên Gundam")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(0, 100000000, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        // --- CÁC THUỘC TÍNH MỚI CHO GUNDAM ---
        [StringLength(20)]
        public string? Grade { get; set; } // VD: HG, MG, RG, PG, SD

        [StringLength(20)]
        public string? Scale { get; set; } // VD: 1/144, 1/100, 1/60

        [StringLength(50)]
        public string? Brand { get; set; } // VD: Bandai, Daban, Motor Nuclear...
        // -------------------------------------

        public string? ImageUrl { get; set; }
        public List<ProductImage>? Images { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}