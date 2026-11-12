using System;
using Npgsql;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;

namespace BLL
{
    public class subscriptionservices
    {
        public List<subscriptiondto> Getsubsc()
        {
            using (var db = new basegEntities())
            {
                return db.subscription.Select(c => new subscriptiondto//для кажд кл создаем и заполняем dto чтобы передать в pl 
                {
                    id = c.subscription_id,
                    client_id=c.client_id, 
                    cost=c.cost,
                    discount= c.discount,
                    purchase_date = c.purchase_date,
                    validity_period = c.validity_period,
                    total_class= c.total_class,
                    remaining_class= c.remaining_class,
                    final_cost = c.final_cost,
                    social_discount = c.social_discount
                }).ToList();
            }
        }
        public decimal GetSocialDiscount(int clientId)
        {
            using (var context = new basegEntities())
            {
                var result = context.Database.SqlQuery<SocialDiscountResult>(
                    "SELECT get_social_discount(:p_client_id) AS SocialDiscount",
                    new Npgsql.NpgsqlParameter(":p_client_id", clientId)
                ).ToList();

                if (result != null && result.Count > 0)
                {
                    return result[0].SocialDiscount;
                }

                return 0;
            }
        }
        public List<object> Sum()
        {
            using (var context = new basegEntities())
            {
                var report = from s in context.subscription
                             join c in context.client on s.client_id equals c.client_id

                             group s by new { c.client_id } into g//группа абонемен для 1 кл столб id c id s и про абонемнты 
                             where g.Sum(x => x.final_cost) > 5000
                             orderby g.Sum(x => x.final_cost) descending
                             select new
                             {
                                 ID_клиента = g.Key.client_id,
                                 ФИО_клиента = (from x in g select x.client.full_name).FirstOrDefault(),//список 

                                 Количество_абонементов = g.Count(),
                                 Общая_сумма = g.Sum(x => x.final_cost),
                                 a = (from x in g select x.subscription_id),
                                 Первый_абонемент = g.Min(x => x.purchase_date),
                                 Последний_абонемент = g.Max(x => x.purchase_date)

                             };
                
                return report.ToList<object>();
            }
        }
        public void Add(subscriptiondto dto)
        {
            using (var db = new basegEntities())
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
                db.subscription.Add(sub);
                db.SaveChanges();
            }
        } 


        public decimal Calculcost(int subscriptionid, decimal newCost, int newTotalClass)
        {
            using (var context = new basegEntities())
            {
                var subscrip = context.subscription.Find(subscriptionid);//абонемнт 
                if (subscrip == null)
                    throw new Exception("Абонемент не найден");
                decimal discount = 0;
                int total_class = subscrip.total_class ??0;
                if (total_class >= 40) discount = 20;
                else if (total_class >= 30) discount = 15;
                else if (total_class >= 20) discount = 10;
                else if (total_class >= 10) discount = 5;
                decimal socialDiscount = 0; 
                var client= context.client.Find(subscrip.client_id);
                if (client != null)
                {
                    int age=DateTime.Now.Year-client.birth_date.Year;
                    string gender = client.gender;
                    if(age<=12)
                        socialDiscount = 10;
                    if (((gender == "M" || gender == "m") && age >= 65)|| (gender == "W" || gender == "w") && age >= 60)
                        socialDiscount = 10; 

                }
                decimal totalDiscount = discount + socialDiscount;
                if (totalDiscount > 25) totalDiscount = 25;

                decimal baseCost = subscrip.cost ?? 0;
                decimal finalCost = baseCost * (100 - totalDiscount) / 100;
                if (finalCost < 0) finalCost = 0; 

                subscrip.cost = newCost;
                subscrip.total_class = newTotalClass;
                subscrip.discount = discount;
                subscrip.social_discount = socialDiscount;
                subscrip.final_cost = finalCost;
                context.SaveChanges();

                return finalCost;

            }


        }
    }
    public class SocialDiscountResult
    {
        public decimal SocialDiscount { get; set; }
    }
}
