using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
namespace WebBanHoa.Models
{
    //SẢN PHẨM HOA
    public class Flower_Product
    {
        //[Key]
        //public long FlowerId { get; set; } // mã sản phẩm-khóa chính
        //public string Name { get; set; } //Tên hoa
        //public double Price { get; set; }//Giá hoa
        //public int Quantity { get; set; }//Số lượng hoa
        //public string Descriptions { get; set; }//Mô tả
        //public string ImageUrl { get; set; }//link ảnh
        //public virtual Category CategoryId { get; set; }//Loại hoa-khóa ngoại chiếu đến bảng Category
        //public virtual Flower_Supplier SupplierId { get; set; }//nhà cung cấp hoa-Khóa ngoại tham chiếu đến bảng Flower_Supplier  
        [Key]
        public long FlowerId { get; set; }
        
        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(1000, ErrorMessage = "Tên tối đa 1000 ký tự")]
        [Display(Name = "Tên hoa")]
        public string Name { get; set; }

        [Required]
        [Range(100, 999999999, ErrorMessage = "Giá không hợp lệ")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Số lượng phải lớn hơn 0")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Display(Name = "Mô tả")]
        public string Descriptions { get; set; }

        [Required]
        [Display(Name = "Hình ảnh")]
        public string ImageUrl { get; set; }

        // FK Category
        public long CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        // FK Supplier
        public long SupplierId { get; set; }
        [ForeignKey("SupplierId")]
        public virtual Flower_Supplier Supplier { get; set; }
    }
}