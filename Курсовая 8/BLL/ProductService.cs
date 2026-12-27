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


            return _uow.Products.GetAll().Where(p => p.IsAvailable && p.Quantity > 0).Select(p => new ProductDto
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
        public bool CreateProduct(ProductDto dto)
        {
            Product entity;
            if (dto.Type == "Pot")
            {
                entity = new Pot
                {
                    Name = dto.Name,
                    Description = dto.Description ?? "",
                    Price = dto.Price,
                    Quantity = dto.Quantity,
                    ImagePath = dto.ImagePath,
                    IsAvailable = true,
                    Diametr_inner = dto.DiameterInner
                    
                };
            }
            else
            {
                entity = new Plant
                {
                    Name = dto.Name,
                    Description = dto.Description ?? "",
                    Price = dto.Price,
                    Quantity = dto.Quantity,
                    ImagePath = dto.ImagePath,
                    ImagePathTop = dto.ImagePathTop,
                    IsAvailable = true,
                    Recom_diametr = dto.RecomDiameter
                };
            }

            _uow.Products.Create(entity);
            _uow.Save();
            return true;
        }

        public bool UpdateProduct(ProductDto dto)
        {
            var product = _uow.Products.Get(dto.Id);
            if (product == null) return false;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.ImagePath = dto.ImagePath;
            product.ImagePathTop = dto.ImagePathTop;
            product.IsAvailable = dto.IsAvailable;

            if (product is Plant plant)
                plant.Recom_diametr = dto.RecomDiameter;
            if (product is Pot pot)
                pot.Diametr_inner = dto.DiameterInner;

            _uow.Products.Update(product);
            _uow.Save();
            return true;
        }
        public List<ProductDto> GetAllProductsForAdmin()
        {
            return _uow.Products.GetAll().Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Quantity = p.Quantity,
                ImagePath = p.ImagePath ?? "",
                ImagePathTop = p.ImagePathTop ?? "",
                IsAvailable = p.IsAvailable,
                Type = p is Plant ? "Plant" : (p is Pot ? "Pot" : "Unknown"),
                RecomDiameter = p is Plant ? ((Plant)p).Recom_diametr : 0,
                DiameterInner = p is Pot ? ((Pot)p).Diametr_inner : 0
            }).ToList();
        }
        public bool UpdateProductAvailability(int productId, bool isAvailable)
        {
            var product = _uow.Products.Get(productId);
            if (product == null)
            {
                return false;
            }
            product.IsAvailable = isAvailable;
            _uow.Products.Update(product);
            if (!isAvailable)
            {
                var Cartitems = _uow.CartItems.GetAll().Where(ci => ci.ProductId == productId).ToList();
                foreach (var ci in Cartitems)
                    _uow.CartItems.Delete(ci.Id);
            }
            _uow.Save();
            return true;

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
        public bool DeleteProduct(int productId)
        {
            var product = _uow.Products.Get(productId);
            if (product == null) return false;

            
            var cartItems = _uow.CartItems.GetAll()
                .Where(ci => ci.ProductId == productId)
                .ToList();
            foreach (var ci in cartItems)
                _uow.CartItems.Delete(ci.Id);

            
            product.IsAvailable = false;
            _uow.Products.Update(product);

            

            _uow.Save();
            return true;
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
            if (product.Quantity <= 0)
            {
                product.Quantity = 0;
                product.IsAvailable = false;
            }
            _uow.Products.Update(product);
                _uow.Save();

            return true;
            
        }
    }
}