using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IProductService
    {
        List<ProductDto> GetCatalog(); 
        bool UpdateProductAvailability(int productId, bool isAvailable);
        List<ProductDto> GetAllProductsForAdmin();
        bool DeleteProduct(int productId);
        List<ProductDto> Get_podhod_pot(double plantDiameter);
        bool CreateProduct(ProductDto dto);
        bool UpdateProduct(ProductDto dto);
        bool AddToCart(int customerId, int productId);
    }
}
