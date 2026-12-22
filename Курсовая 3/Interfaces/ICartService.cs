using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface ICartService
    {
        List<CartItemDto> GetCart(int customerId);
        bool ChangeQuantity(int cartItemId, int delta);
        bool RemoveFromCart(int cartItemId);
        int GetCartItemsCount(int customerId);
    }
}
