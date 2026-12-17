using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using Interfaces;

namespace BLL
{
    public class subscriptionservices : ISubscriptionService
    {
        private readonly IUnitOfWork _uow;

        public subscriptionservices(IUnitOfWork uow)
        {
            _uow = uow;
        }


        public List<subscriptiondto> GetAll()
        {
            var clients = _uow.Clients.GetAll()
                .GroupBy(c => c.client_id)
                .Select(g => g.First())
                .ToDictionary(c => c.client_id);

            return _uow.Subscriptions.GetAll().Select(s => new subscriptiondto
            {
                id = s.subscription_id,
                client_id = s.client_id,
                ClientName = clients.ContainsKey(s.client_id) ? clients[s.client_id].full_name : "",
                purchase_date = s.purchase_date,
                validity_period = s.validity_period,
                discount = s.discount,
                cost = s.cost,
                total_class = s.total_class,
                remaining_class = s.remaining_class,
                final_cost = s.final_cost,
                social_discount = s.social_discount
            }).ToList();
        }

        public void Add(subscriptiondto dto)
        {
            var sub = new subscription
            {
                client_id = dto.client_id,
                purchase_date = dto.purchase_date,
                validity_period = dto.validity_period,
                discount = dto.discount,
                cost = dto.cost,
                total_class = dto.total_class,
                remaining_class = dto.remaining_class,
                social_discount = dto.social_discount,
                final_cost = dto.final_cost
            };

            _uow.Subscriptions.Create(sub); // id сгенерирует MongoRepository, если 0
            _uow.Save();
        }

        public void Update(subscriptiondto dto)
        {
            var sub = _uow.Subscriptions.Get(dto.id);
            if (sub == null) return;

            sub.client_id = dto.client_id;
            sub.purchase_date = dto.purchase_date;
            sub.validity_period = dto.validity_period;
            sub.discount = dto.discount;
            sub.cost = dto.cost;
            sub.total_class = dto.total_class;
            sub.remaining_class = dto.remaining_class;
            sub.social_discount = dto.social_discount;
            sub.final_cost = dto.final_cost;

            _uow.Subscriptions.Update(sub);
            _uow.Save();
        }

        public void Delete(int id)
        {
            _uow.Subscriptions.Delete(id);
            _uow.Save();
        }

        public decimal Calculcost(int id, decimal cost, int totalClass)
        {
            var sub = _uow.Subscriptions.Get(id);
            if (sub == null) throw new Exception("Абонемент не найден");

            var client = _uow.Clients.Get(sub.client_id);
            if (client == null) throw new Exception("Клиент не найден");

            decimal discount = 0;
            if (totalClass >= 40) discount = 20;
            else if (totalClass >= 30) discount = 15;
            else if (totalClass >= 20) discount = 10;
            else if (totalClass >= 10) discount = 5;

            decimal socialDiscount = GetSocialDiscount(client.client_id);
            decimal totalDiscount = discount + socialDiscount;
            if (totalDiscount > 25) totalDiscount = 25;

            decimal finalCost = cost * (100 - totalDiscount) / 100;
            if (finalCost < 0) finalCost = 0;

            sub.cost = cost;
            sub.total_class = totalClass;
            sub.discount = discount;
            sub.social_discount = socialDiscount;
            sub.final_cost = finalCost;

            _uow.Subscriptions.Update(sub);
            _uow.Save();

            return finalCost;
        }

        public List<ReportModel> GetClientsSumOver5000()
        {
            var clients = _uow.Clients.GetAll().ToDictionary(c => c.client_id);
            var subs = _uow.Subscriptions.GetAll();

            return subs
                .GroupBy(s => s.client_id)
                .Select(g => new
                {
                    ClientId = g.Key,
                    Count = g.Count(),
                    Sum = g.Sum(x => x.final_cost ?? 0),
                    First = g.Min(x => x.purchase_date),
                    Last = g.Max(x => x.purchase_date)
                })
                .Where(x => x.Sum > 5000)
                .Select(x => new ReportModel
                {
                    ID_клиента = x.ClientId,
                    ФИО_клиента = clients.ContainsKey(x.ClientId) ? clients[x.ClientId].full_name : "",
                    Количество_абонементов = x.Count,
                    Общая_сумма = x.Sum,
                    Первый_абонемент = x.First,
                    Последний_абонемент = x.Last
                })
                .OrderByDescending(r => r.Общая_сумма)
                .ToList();
        }

        public decimal CalculateOnly(decimal cost, int totalClass, int clientId)
        {
            var client = _uow.Clients.Get(clientId);
            if (client == null) return 0;

            decimal discount = 0;
            if (totalClass >= 40) discount = 20;
            else if (totalClass >= 30) discount = 15;
            else if (totalClass >= 20) discount = 10;
            else if (totalClass >= 10) discount = 5;

            decimal socialDiscount = GetSocialDiscount(clientId);
            decimal totalDiscount = discount + socialDiscount;
            if (totalDiscount > 25) totalDiscount = 25;

            return cost * (100 - totalDiscount) / 100;
        }

        public decimal GetSocialDiscount(int clientId)
        {
            var client = _uow.Clients.Get(clientId);
            if (client == null) return 0;

            int age = DateTime.Now.Year - client.birth_date.Year;
            string gender = client.gender ?? "";

            if (age <= 12) return 10;
            if (((gender == "M" || gender == "m") && age >= 65) ||
                ((gender == "W" || gender == "w") && age >= 60))
                return 10;

            return 0;
        }
    }

    
    public class SocialDiscountResult
    {
        public decimal SocialDiscount { get; set; }
    }
}