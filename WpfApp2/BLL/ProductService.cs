using DAL;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class ProductService
    {
        
        public List<ProductDto> GetCatalog()
        {
            using (var db = new StContext())
            {
                
                return db.Product.Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    ImagePath = p.ImagePath,
                    
                    Type = p is Plant ? "Plant" : (p is Pot ? "Pot" : "Unknown")
                }).ToList();
            }
        }

        
        public bool AddToCart(int customerId, int productId)
        {
            using (var db = new StContext())
            {
                //есть ли товар в наличии
                var product = db.Product.FirstOrDefault(p => p.Id == productId);
                if (product == null || product.Quantity <= 0) return false;

                //есть ли уже этот товар в корзине
                var cartItem = db.CartItem.FirstOrDefault(ci => ci.CustomerId == customerId && ci.ProductId == productId);
                if (cartItem != null)
                {
                    cartItem.Quantity += 1;
                }
                else
                {
                    db.CartItem.Add(new CartItem
                    {
                        CustomerId = customerId,
                        ProductId = productId,
                        Quantity = 1,
                        Purchase_price = product.Price
                    });
                }

                
                product.Quantity -= 1;

                db.SaveChanges();
                return true;
            }
        }
    }
}