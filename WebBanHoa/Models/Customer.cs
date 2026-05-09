using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
namespace WebBanHoa.Models
{
    //KHÁCH HÀNG
    public class Customer
    {
        [Key]
        public long CustomerId { get; set; } // mã khách hàng-khóa chính
        
        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        [StringLength(1000, ErrorMessage = "Tên tối đa 1000 ký tự")]
        [Display(Name = "Tên khách hàng")]
        public string FullName { get; set; }//Họ tên khách hàng

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^\+?\d{8,15}$", ErrorMessage = "Số điện thoại không hợp lệ ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }//SĐT

        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}$",ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }//Email
        public string Address { get; set; }//Địa chỉ
                                           //public virtual UserAccount UserAcount { get; set; }

        
        public long? UserAccountId { get; set; }
        
        [ForeignKey("UserAccountId")]
        public virtual UserAccount UserAccount { get; set; }
    }
}