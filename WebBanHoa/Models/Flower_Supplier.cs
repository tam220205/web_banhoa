using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace WebBanHoa.Models
{
    //Nhà cung cấp
    public class Flower_Supplier
    {
        [Key]
        public long SupplierId { get; set; } //Mã nhà cung cấp

        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống")]
        [StringLength(1000, ErrorMessage = "Tên tối đa 1000 ký tự")]
        [Display(Name = "Tên nhà cung cấp")]
        public string Name { get; set; }//Tên nhà cung cấp

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^\+?\d{8,15}$", ErrorMessage = "Số điện thoại không hợp lệ ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }//SĐT
        public string Address { get; set; }//Địa chỉ
    }
}