using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
namespace WebBanHoa.Models
{
    //ĐƠN HÀNG
    public class Order
    {
        //[Key]
        //public long OrderId { get; set; } //mã đơn hàng-khóa chính
        //public DateTime OrderDate { get; set; }//Ngày đặt
        //public double Total { get; set; }//Tổng tiền
        //public string Status { get; set; }//Tình trạng có thể là 1 trong 4 cái sau Pending / Shipping / Done / Cancel
        //public virtual Customer CustomerId { get; set; }//Người đặt-khóa ngoại tham chiếu đến bảng Customer

        [Key]
        public long OrderId { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        // Thêm mới — dùng để lưu thông tin khách mua

        [Required(ErrorMessage = "Thông tin tên của khách hàng không được để trống")]
        [StringLength(1000, ErrorMessage = "Tên tối đa 1000 ký tự")]
        [Display(Name = "Thông tin tên khách hàng")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^\+?\d{8,15}$", ErrorMessage = "Số điện thoại không hợp lệ ")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}$", ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }
        public string Address { get; set; }
        // FK Customer
        public long CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

    }
}