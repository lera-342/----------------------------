using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Moq;
using Interfaces;


using Tests.Mocks;

namespace TestProject1
{
    public static class MockUoWRepository
    {
        public static Mock<IUnitOfWork> GetMock()
        {
            var mock = new Mock<IUnitOfWork>();

            // настроенные моки репозиториев
            var mockClients = MockClientRepository.GetMock();
            var mockSubscriptions = MockSubscriptionRepository.GetMock();

            // привязка к unitOfWork
            mock.Setup(u => u.Clients).Returns(mockClients.Object);
            mock.Setup(u => u.Subscriptions).Returns(mockSubscriptions.Object);

           
            mock.Setup(u => u.Save());

            return mock;
        }
    }
}
