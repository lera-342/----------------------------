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
            var clients = _uow.Clients.GetAll().ToDictionary(c => c.client_id);
            return _uow.Subscriptions.GetAll().Select(s => new subscriptiondto
            {
                id = s.subscription_id,
                ClientName = clients.ContainsKey(s.client_id) ? clients[s.client_id].full_name : "",
                client_id = s.client_id,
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
            _uow.Subscriptions.Create(new subscription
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
            });
            _uow.Save();
        }

        public void Update(subscriptiondto dto)
        {
            var s = _uow.Subscriptions.Get(dto.id);
            if (s == null) return;
            s.client_id = dto.client_id;
            s.purchase_date = dto.purchase_date;
            s.validity_period = dto.validity_period;
            s.discount = dto.discount;
            s.cost = dto.cost;
            s.total_class = dto.total_class;
            s.remaining_class = dto.remaining_class;
            s.social_discount = dto.social_discount;
            s.final_cost = dto.final_cost;
            _uow.Subscriptions.Update(s);
            _uow.Save();
        }

        public void Delete(int id)
        {
            _uow.Subscriptions.Delete(id);
            _uow.Save();
        }

        public decimal Calculcost(int id, decimal cost, int totalClass)
        {
            var subscrip = _uow.Subscriptions.Get(id);
            if (subscrip == null)
                throw new Exception("Абонемент не найден");

            decimal discount = 0;
            if (totalClass >= 40) discount = 20;
            else if (totalClass >= 30) discount = 15;
            else if (totalClass >= 20) discount = 10;
            else if (totalClass >= 10) discount = 5;

            decimal socialDiscount = 0;
            var client = _uow.Clients.Get(subscrip.client_id);
            if (client != null)
            {
                int age = DateTime.Now.Year - client.birth_date.Year;
                string gender = client.gender ?? "";
                if (age <= 12) socialDiscount = 10;
                if (((gender == "M" || gender == "m") && age >= 65) ||
                    ((gender == "W" || gender == "w") && age >= 60))
                    socialDiscount = 10;
            }

            decimal totalDiscount = discount + socialDiscount;
            if (totalDiscount > 25) totalDiscount = 25;

            decimal finalCost = cost * (100 - totalDiscount) / 100;
            if (finalCost < 0) finalCost = 0;

            subscrip.cost = cost;
            subscrip.total_class = totalClass;
            subscrip.discount = discount;
            subscrip.social_discount = socialDiscount;
            subscrip.final_cost = finalCost;
            _uow.Subscriptions.Update(subscrip);
            _uow.Save();

            return finalCost;
        }

        public List<ReportModel> GetClientsSumOver5000()
        {
            var subs = _uow.Subscriptions.GetAll().ToList();
            var clients = _uow.Clients.GetAll().ToDictionary(c => c.client_id);

            return subs
                .GroupBy(s => s.client_id)
                .Where(g => g.Sum(x => x.final_cost ?? 0) > 5000)
                .OrderByDescending(g => g.Sum(x => x.final_cost ?? 0))
                .Select(g => new ReportModel
                {
                    ID_клиента = g.Key,
                    ФИО_клиента = clients.ContainsKey(g.Key) ? clients[g.Key].full_name : "",
                    Количество_абонементов = g.Count(),
                    Общая_сумма = g.Sum(x => x.final_cost ?? 0),
                    Первый_абонемент = g.Min(x => x.purchase_date),
                    Последний_абонемент = g.Max(x => x.purchase_date)
                })
                .ToList();
        }
        public decimal CalculateOnly(decimal cost, int totalClass, int clientId)
        {
            // 1. Скидка за количество занятий
            decimal discount = 0;
            if (totalClass >= 40) discount = 20;
            else if (totalClass >= 30) discount = 15;
            else if (totalClass >= 20) discount = 10;
            else if (totalClass >= 10) discount = 5;

            // 2. Социальная скидка
            decimal socialDiscount = 0;
            var client = _uow.Clients.Get(clientId); // Ищем клиента по ID, переданному из формы
            if (client != null)
            {
                int age = DateTime.Now.Year - client.birth_date.Year;
                string gender = client.gender ?? "";
                if (age <= 12) socialDiscount = 10;
                if (((gender == "M" || gender == "m") && age >= 65) ||
                    ((gender == "W" || gender == "w") && age >= 60))
                    socialDiscount = 10;
            }

            // 3. Итоговая скидка (не более 25%)
            decimal totalDiscount = discount + socialDiscount;
            if (totalDiscount > 25) totalDiscount = 25;

            // 4. Итоговая стоимость
            decimal finalCost = cost * (100 - totalDiscount) / 100;
            if (finalCost < 0) finalCost = 0;

            return finalCost;
        }


        public decimal GetSocialDiscount(int clientId)
        {
            var client = _uow.Clients.Get(clientId);
            if (client == null) return 0;

            int age = DateTime.Now.Year - client.birth_date.Year;
            string gender = client.gender ?? "";

            if (age <= 12)
                return 10;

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