using DAL;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class CartService
    {
        public List<CartItemDto> GetCart(int customerId)
        {
            using (var db = new StContext())
            {
                return db.CartItem
                         .Include(ci => ci.Product)
                         .Where(ci => ci.CustomerId == customerId)
                         .Select(ci => new CartItemDto
                         {
                             Id = ci.Id,
                             ProductId = ci.ProductId,
                             ProductName = ci.Product.Name,
                             Price = ci.Purchase_price,
                             Quantity = ci.Quantity
                         }).ToList();
            }
        }
        public bool RemoveFromCart(int cartItemId)
        {
            using (var db = new StContext())
            {
                var item = db.CartItem.FirstOrDefault(ci => ci.Id == cartItemId);
                if (item != null)
                {
                    db.CartItem.Remove(item);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }
        public bool ChangeQuantity(int cartItemId, int delta)
        {
            using (var db = new StContext())
            {
                var item = db.CartItem.FirstOrDefault(ci => ci.Id == cartItemId);
                if (item == null) return false;

                item.Quantity += delta;

                if (item.Quantity <= 0)
                {
                    db.CartItem.Remove(item); // удаляем товар
                }

                db.SaveChanges();
                return true;
            }
        }
        public int GetCartItemsCount(int customerId)
        {
            using (var db = new StContext())
            {
                
                var count = db.CartItem
                              .Where(ci => ci.CustomerId == customerId)
                              .Sum(ci => (int?)ci.Quantity) ?? 0; 
                return count;
            }
        }
    }
}