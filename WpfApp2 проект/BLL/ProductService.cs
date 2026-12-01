using System.Collections.Generic;
using System.Linq;

using Interfaces;
using Domain;

namespace BLL
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        public ProductService(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public List<ProductDto> GetCatalog()
        {


            return _uow.Products.GetAll().Select(p => new ProductDto
            {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    ImagePath = p.ImagePath ?? "",
                    ImagePathTop =  p.ImagePathTop ?? "",

                    Type = p is Plant ? "Plant" : (p is Pot ? "Pot" : "Unknown"),
                    RecomDiameter = p is Plant ? ((Plant)p).Recom_diametr : 0,
                    DiameterInner = p is Pot ? ((Pot)p).Diametr_inner : 0
                }).ToList();
            
        }

        public List<ProductDto> Get_podhod_pot(double plantDiameter)
        {
            
                return _uow.Products.GetAll().OfType<Pot>().Where(pot => pot.Diametr_inner >= plantDiameter).Select(
                    pot => new ProductDto
                    {
                        Id = pot.Id,
                        Name = pot.Name,
                        Price = pot.Price,
                        ImagePath = pot.ImagePath,
                        DiameterInner = pot.Diametr_inner,
                        Type = "Pot",
                    }).ToList();
            

        }
        public bool AddToCart(int customerId, int productId)
        {
            
                //есть ли товар в наличии
                var product = _uow.Products.Get(productId);
                if (product == null || product.Quantity <= 0) return false;

                //есть ли уже этот товар в корзине
                var existing = _uow.CartItems.GetAll().FirstOrDefault(ci => ci.CustomerId == customerId && ci.ProductId == productId);
                if (existing != null)
                {
                    existing.Quantity += 1;
                    _uow.CartItems.Update(existing);
                }
                else
                {
                    _uow.CartItems.Create(new CartItem
                    {
                        CustomerId = customerId,
                        ProductId = productId,
                        Quantity = 1,
                        Purchase_price = product.Price
                    });
                }

                
                product.Quantity -= 1;
                _uow.Products.Update(product);
                _uow.Save();

            return true;
            
        }
    }
}