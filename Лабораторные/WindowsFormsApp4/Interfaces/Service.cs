using System.Collections.Generic;


namespace Interfaces
{
    public interface IClientService
    {
        List<clientdto> GetAll();
        void Add(clientdto dto);
        void Update(clientdto dto);
        void Delete(int id);
    }

    public interface ISubscriptionService
    {
        List<subscriptiondto> GetAll();
        void Add(subscriptiondto dto);
        void Update(subscriptiondto dto);
        void Delete(int id);
        decimal Calculcost(int id, decimal cost, int totalClass);
        List<object> GetClientsSumOver5000();
        decimal GetSocialDiscount(int clientId);
    }
}