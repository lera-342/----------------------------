using Moq;
using Interfaces;
using Domain;
using System.Collections.Generic;
using System.Linq;
using Moq;
using Domain;

using Interfaces;

namespace Tests.Mocks
{
    public static class MockSubscriptionRepository
    {
        
        public static List<subscription> subscriptions => new List<subscription>()
        {
            new subscription() { subscription_id = 1, client_id = 1, cost = 5000, total_class = 20, final_cost = 4000, purchase_date = System.DateTime.Now.AddDays(-10) },
            new subscription() { subscription_id = 2, client_id = 1, cost = 6000, total_class = 40, final_cost=5000, purchase_date = System.DateTime.Now.AddDays(-5) },
            new subscription() { subscription_id = 3, client_id = 2, cost = 2000, total_class = 10, final_cost = 1800, purchase_date = System.DateTime.Now }
        };

        public static Mock<IRepository<subscription>> GetMock()
        {
            var mock = new Mock<IRepository<subscription>>();

            mock.Setup(m => m.GetAll()).Returns(() => subscriptions);

            mock.Setup(m => m.Get(It.IsAny<int>()))
                .Returns((int id) => subscriptions.FirstOrDefault(o => o.subscription_id == id));

            return mock;
        }
    }
}