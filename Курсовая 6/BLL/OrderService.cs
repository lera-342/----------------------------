using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Interfaces;

namespace BLL
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public bool IsProfileComplete(int customerId)
        {
            var user = _uow.Users.Get(customerId);
            if (user == null)
            {
                return false;
            }
            return !string.IsNullOrWhiteSpace(user.Full_name)
                && !string.IsNullOrWhiteSpace(user.Email)
                && !string.IsNullOrWhiteSpace(user.Phone);
        }
        public ProfileDto GetProfile(int customerId)
        {
            var user = _uow.Users.Get(customerId);
            if (user == null)
            {
                return null;
            }
            return new ProfileDto
            {
                Id = user.Id,
                Login = user.Login,
                Full_name = user.Full_name ?? "",
                Email = user.Email ?? "",
                Phone = user.Phone ?? ""

            };

        } 
        public void UpdateProfile(int customerId, string fullname, string phone, string email)
        {
            var user = _uow.Users.Get(customerId);
            if (user == null)
            {
                return;
            }
            user.Full_name = fullname?.Trim();
            user.Email = email?.Trim();
            user.Phone = phone?.Trim();
            _uow.Users.Update(user);
            _uow.Save();
        }
        public RevenueReportDto GetRevenueReport(DateTime from, DateTime to)
        {
            var fromUtc = from.Date.ToUniversalTime();
            var toUtc = to.Date.AddDays(1).ToUniversalTime();

            var orders = GetAllOrders()
                .Where(o => o.CreatedAt >= fromUtc && o.CreatedAt < toUtc)
                .ToList();
            var productLines = orders
        .SelectMany(o => o.Items ?? new List<OrderItemDto>())
        .GroupBy(i => i.ProductName)
        .Select(g => new ProductSalesLineDto
        {
            ProductName = g.Key,
            Quantity = g.Sum(x => x.Quantity),
            Sum = g.Sum(x => x.Quantity * x.Price)
        })
        .OrderByDescending(x => x.Sum)
        .ToList();
            double revenue = orders.Sum(o => o.Total);
            return new RevenueReportDto
            {
                From = from.Date,
                To = to.Date,
                OrdersCount = orders.Count,
                Revenue = revenue,
                
                Products = productLines
            };
        }
        public bool MarkOrderPaid(int orderId)
        {
            var order = _uow.Orders.Get(orderId);
            if (order == null) return false;
            // если есть enum: order.Status = OrderStatus.PAID; или CONFIRMED
            order.Status = OrderStatus.PAID; // подставь свой статус
            _uow.Orders.Update(order);
            _uow.Save();
            return true;
        }
        public double GetOrderTotal(int orderId)
        {
            var o = _uow.Orders.Get(orderId);
            return o?.Total_amount ?? 0;
        }
        public List<string> GetPickupPoints()
        {
            return new List<string> {
                "Пункт выдачи: ул. Сарментовой, д. 10",
                "Пункт выдачи: ул. Матвиевского, д. 15",
                "Пункт выдачи: ул. Бубнова, д. 50"
            };
        }
        public int CreateOrder(int customerId, string deliveryType, string? pickupPoint, string? deliveryAddress, double? lat, double? lon)
        {
            if (!IsProfileComplete(customerId))
            {
                return 0;
            }
            var CartItems = _uow.CartItems.GetAll().Where(ci => ci.CustomerId == customerId).ToList();
            if (CartItems == null)
            {
                return 0;
            }
            if (deliveryType == "Самовывоз" && string.IsNullOrWhiteSpace(pickupPoint))
                return 0;

            if (deliveryType == "Доставка" && string.IsNullOrWhiteSpace(deliveryAddress))
                return 0;
            var order = new Order
            {
                CustomerId = customerId,
                Status = OrderStatus.NEW, 
                CreatedAt = DateTime.UtcNow,
                DeliveryType = deliveryType,
                PickupPoint = deliveryType == "Самовывоз" ? pickupPoint : null,
                DeliveryAddress = deliveryType == "Доставка" ? deliveryAddress : null,
                DeliveryLat= lat,
                DeliveryLon= lon,

                Total_amount = 0
            };
            double total = 0;
            foreach (var ci in CartItems)
            {
                var line = ci.Quantity * ci.Purchase_price;
                total += line;
                order.Items.Add(new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Purchase_price = ci.Purchase_price,

                });
            }
            order.Total_amount = total;
            _uow.Orders.Create(order);

            // очистить корзину
            foreach (var ci in CartItems.ToList())
                _uow.CartItems.Delete(ci.Id);

            _uow.Save();
            return order.Id;

        }
        public List<OrderDto> GetAllOrders()
        {
            var orders = _uow.GetOrdersWithItems()
                .OrderByDescending(o => o.Id)
                .ToList();

            return orders.Select(o =>
            {
                var items = o.Items ?? new List<OrderItem>();
                return new OrderDto
                {
                    Id = o.Id,
                    CreatedAt = o.CreatedAt,
                    Total = o.Total_amount,
                    Status = o.Status.ToString(),
                    DeliveryType = o.DeliveryType ?? "",
                    AddressInfo = o.DeliveryType == "Самовывоз"
                        ? (o.PickupPoint ?? "")
                        : (o.DeliveryAddress ?? ""),
                    Items = items.Select(i =>
                    {
                        var product = _uow.Products.Get(i.ProductId);
                        return new OrderItemDto
                        {
                            ProductName = product?.Name ?? $"Товар #{i.ProductId}",
                            Quantity = i.Quantity,
                            Price = i.Purchase_price
                        };
                    }).ToList()
                };
            }).ToList();
        }
        public List<OrderDto> GetOrderHistory(int customerId)
        {
            var orders = _uow.Orders.GetAll().Where(c => c.CustomerId == customerId).OrderByDescending(o => o.Id)
.ToList();
            return orders.Select(o =>
            {
                var items = o.Items;
                if (items == null || items.Count == 0)
                {
                    
                    items = new List<OrderItem>();
                }
                return new OrderDto
                {
                    Id = o.Id,
                    CreatedAt = o.CreatedAt,
                    Total = o.Total_amount,
                    Status = o.Status.ToString(),
                    DeliveryType = o.DeliveryType ?? "",
                    AddressInfo = o.DeliveryType == "Самовывоз"
                        ? (o.PickupPoint ?? "")
                        : (o.DeliveryAddress ?? ""),
                    Items = items.Select(i =>
                    {
                        var product = _uow.Products.Get(i.ProductId);
                        return new OrderItemDto
                        {
                            ProductName = product?.Name ?? $"Товар #{i.ProductId}",
                            Quantity = i.Quantity,
                            Price = i.Purchase_price
                        };
                    }).ToList()
                };
            }).ToList();
        }

    }
}
