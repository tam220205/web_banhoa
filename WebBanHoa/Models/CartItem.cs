using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBanHoa.Models
{
    public class CartItem
    {
        public Flower_Product Product { get; set; }
        public int Quantity { get; set; }
    }
}