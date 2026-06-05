using System.ComponentModel.DataAnnotations;

namespace BaiTapBuoi3.Models
{
    public class AddBookViewModel
    {
        [Required(ErrorMessage = "Không được để trống")]
        [Display(Name = "Tên sách")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá phải lớn hơn 0")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá")]
        public decimal? Price { get; set; }
    }
}
