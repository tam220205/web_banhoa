using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace WebBanHoa.Models
{
    //LOẠI HOA
    public class Category
    {
        [Key]
        public long CategoryId { get; set; } //mã hoa - khóa chính
        public string Name { get; set; } //Tên loại hoa
        public string Descriptions { get; set; } //mô tả loại hoa
    }
}