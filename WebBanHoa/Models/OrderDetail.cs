using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
namespace WebBanHoa.Models
{
    //Chi tiết đơn hàng
    public class OrderDetail
    {
        //[Key]
        //public long OrderDetailld { get; set; }//mã chi tiết đơn hàng-khóa chính
        //public long Quantity { get; set; }//Số lượng
        //public double UnitPrice { get; set; }//Giá tại thời điểm mua
        //public virtual Order OrderId { get; set; }//Thuộc đơn nào-khóa ngoại tham chiếu đến bảng Order
        //public virtual Flower_Product FlowerId { get; set; } //Sản phẩm-Khóa ngoại tham chiếu đến bảng Flower_Products
        [Key]
        public long OrderDetailId { get; set; }

        public long OrderId { get; set; }
        public long FlowerId { get; set; }
        public long Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("FlowerId")]
        public virtual Flower_Product Flower_Product { get; set; }
    }
}