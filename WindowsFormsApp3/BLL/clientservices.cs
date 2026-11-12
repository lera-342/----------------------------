using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class clientservices
    {
        public List<clientdto> Getcl()
        {
            using (var db = new basegEntities())
            {
                return db.client.Select(c => new clientdto//для кажд кл создаем и заполняем dto чтобы передать в pl 
                {
                    id = c.client_id,
                    fullname = c.full_name,
                    birthdate = c.birth_date,
                    contact = c.contacts,
                    gender = c.gender
                }).ToList();
            }
        }
        public void Add(clientdto dto)// передаёт clientdto преобразует в client 
        {
            using (var db = new basegEntities())
            {
                var client = new client
                {
                    full_name = dto.fullname,
                    birth_date = dto.birthdate,
                    contacts = dto.contact,
                    gender = dto.gender
                };
                db.client.Add(client);//запол поля client через dto 
                db.SaveChanges();
            }

        }
        public void Update(clientdto dto)
        {
            using (var db = new basegEntities())
            {
                var client = db.client.Find(dto.id);
                if (client != null)
                {
                    client.full_name = dto.fullname;
                    client.birth_date = dto.birthdate;
                    client.contacts = dto.contact;
                    client.gender = dto.gender;
                    db.SaveChanges();
                }
            }

        }
        public void Delete(int id)
        {
            using (var db = new basegEntities())
            {
                var client = db.client.Find(id);
                if (client != null)
                {
                    db.client.Remove(client);
                    db.SaveChanges();
                }
            }
        }
    }
}
