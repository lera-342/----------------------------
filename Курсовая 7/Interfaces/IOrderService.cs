using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IOrderService
    {
        bool IsProfileComplete(int customerId);
        ProfileDto GetProfile(int customerId);
        void UpdateProfile(int customerId, string fullName, string email, string phone);
        double GetOrderTotal(int orderId);
        RevenueReportDto GetRevenueReport(DateTime from, DateTime to);
        bool MarkOrderPaid(int orderId); 

        List<string> GetPickupPoints();

        
        int CreateOrder(int customerId, string deliveryType,
                        string? pickupPoint, string? deliveryAddress, double? lat, double? lon);

        List<OrderDto> GetOrderHistory(int customerId);
        List<OrderDto> GetAllOrders();
    }
}
