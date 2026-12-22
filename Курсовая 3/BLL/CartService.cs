using System.Collections.Generic;
using System.Linq;

using Interfaces;
using Domain;

using Microsoft.EntityFrameworkCore;

namespace BLL
{
    public class CartService : ICartService //просят у UnitOfWork репозитории, чтобы получить данные, и обрабатывают их
    {
        private readonly IUnitOfWork _uow;
        public CartService(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public List<CartItemDto> GetCart(int customerId)
        {
            var items = _uow.CartItems.GetAll()
                .Where(ci => ci.CustomerId == customerId)
                .ToList();

            return items.Select(ci =>
            {
                var product = _uow.Products.Get(ci.ProductId);

                return new CartItemDto
                {
                    Id = ci.Id,
                    ProductId = ci.ProductId,
                    ProductName = product?.Name ?? "",
                    Price = ci.Purchase_price,
                    Quantity = ci.Quantity,
                    Type = product is Plant ? "Plant" : product is Pot ? "Pot" : "",
                    ImagePath = product?.ImagePath ?? "",
                    DiameterInner = product is Pot pot ? pot.Diametr_inner : 0
                };
            }).ToList();
        }
        public bool RemoveFromCart(int cartItemId)
        {
            
                var item = _uow.CartItems.GetAll().FirstOrDefault(ci => ci.Id == cartItemId);
                if (item != null)
                {
                    _uow.CartItems.Delete(cartItemId);
                _uow.Save();
                return true;
                }
                return false;
            
        }
        public bool ChangeQuantity(int cartItemId, int delta)
        {
         
            var item = _uow.CartItems.Get(cartItemId);
            if (item == null) return false;

                item.Quantity += delta;
            if (item.Quantity <= 0)
                {
                _uow.CartItems.Delete(cartItemId); // удаляем товар
                }
            else
                _uow.CartItems.Update(item);

            _uow.Save();
            return true;
            
        }
        public int GetCartItemsCount(int customerId)
        {
            
              
                var count = _uow.CartItems.GetAll()
                              .Where(ci => ci.CustomerId == customerId)
                              .Sum(ci => (int?)ci.Quantity) ?? 0; 
                return count;
            
        }
    }
}