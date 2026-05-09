using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebBanHoa.Models
{
    public static class CartManager
    {
        private const string CartKey = "CART";

        public static List<CartItem> GetCart()
        {
            var cart = HttpContext.Current.Session[CartKey] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                HttpContext.Current.Session[CartKey] = cart;
            }
            return cart;
        }

        public static void AddToCart(Flower_Product product)
        {
            var cart = GetCart();
            var existing = cart.FirstOrDefault(x => x.Product.FlowerId == product.FlowerId);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Product = product,
                    Quantity = 1
                });
            }
            SaveCart(cart);
        }

        public static void Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(p => p.Product.FlowerId == id);
            if (item != null)
                cart.Remove(item);
            SaveCart(cart);
        }

        public static decimal GetTotal()
        {
            var cart = GetCart();

            if (cart == null || !cart.Any())
                return 0;

            return cart.Sum(x => x.Product.Price * x.Quantity);
        }
        public static void Add(long productId, int amount)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.FlowerId == productId);

            if (item != null)
            {
                item.Quantity += amount;

                // Nếu giảm xuống 0 hoặc bé hơn thì xoá luôn
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            SaveCart(cart);
        }
        private static void SaveCart(List<CartItem> cart)
        {
            HttpContext.Current.Session[CartKey] = cart;
        }
        public static void SetQuantity(long productId, int qty)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.FlowerId == productId);
            if (item != null)
            {
                if (qty <= 0) cart.Remove(item);
                else item.Quantity = qty;
            }
            SaveCart(cart);
        }
        public static void Clear()
        {
            HttpContext.Current.Session["CART"] = null;
        }


    }
}