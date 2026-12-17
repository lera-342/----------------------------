using BLL;
using Interfaces;
using NUnit.Framework;
using TestProject1;
using Tests.Mocks;

namespace Tests
{
    [TestFixture]
    public class ReportServiceTests
    {
        [Test]
        public void GetClientsSumOver5000_ReturnsCorrectCount()
        {
            
            // мок репозитория отчетов 
            var mockUow = MockUoWRepository.GetMock();

            var service = new subscriptionservices(mockUow.Object);

            var result = service.GetClientsSumOver5000();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Иванов Иван", result[0].ФИО_клиента);
        }
        [Test]
        public void GetSocialDiscount_Child_Returns10()
        {
            
            var mockUow = MockUoWRepository.GetMock();
            var service = new subscriptionservices(mockUow.Object);
            int childClientId = 2; 

            var result = service.GetSocialDiscount(childClientId);

            Assert.AreEqual(10, result);
        }
        [Test]
        public void CalculateOnly_AdultWith20Classes_Returns900()
        {
            
            var mockUow = MockUoWRepository.GetMock();
            var service = new subscriptionservices(mockUow.Object);
            int clientId = 1; 
            decimal cost = 1000;
            int totalClass = 20; 

            var result = service.CalculateOnly(cost, totalClass, clientId);

            Assert.AreEqual(900, result);
        }
        [Test]
        public void GetSocialDiscount_Adult_Returns0()
        {
            
            var mockUow = MockUoWRepository.GetMock();
            var service = new subscriptionservices(mockUow.Object);
            int adultClientId = 1; 

            var result = service.GetSocialDiscount(adultClientId);

            Assert.AreEqual(0, result);
        } 
        [TestFixture]
        public class NegativeTests 
        {
            [Test]
            public void Calculcost_SubscriptionNotFound_ThrowsException()
            {
                
                var mockUow = MockUoWRepository.GetMock(); 
                var service = new subscriptionservices(mockUow.Object);
                int nonExistentId = 999; 

                var ex = Assert.Throws<Exception>(() => service.Calculcost(nonExistentId, 1000, 20));

                Assert.That(ex.Message, Is.EqualTo("Абонемент не найден"));
            }
        }
    }
}