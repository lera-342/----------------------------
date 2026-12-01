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
        List<ProductDto> Get_podhod_pot(double plantDiameter);
        bool AddToCart(int customerId, int productId);
    }
}
