using System;
using System.Collections.Generic;
using System.Linq;

using Domain;
using Interfaces;

namespace BLL
{
    public class clientservices : IClientService
    {
        private readonly IUnitOfWork _uow;

        public clientservices(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<clientdto> GetAll()
        {
            return _uow.Clients.GetAll().Select(c => new clientdto
            {
                id = c.client_id,
                fullname = c.full_name,
                birthdate = c.birth_date,
                contact = c.contacts,
                gender = c.gender
            }).ToList();
        }

        public void Add(clientdto dto)
        {
            _uow.Clients.Create(new client
            {
                full_name = dto.fullname,
                birth_date = dto.birthdate,
                contacts = dto.contact,
                gender = dto.gender
            });
            _uow.Save();
        }

        public void Update(clientdto dto)
        {
            var c = _uow.Clients.Get(dto.id);
            if (c == null) return;
            c.full_name = dto.fullname;
            c.birth_date = dto.birthdate;
            c.contacts = dto.contact;
            c.gender = dto.gender;
            _uow.Clients.Update(c);
            _uow.Save();
        }

        public void Delete(int id)
        {
            foreach (var s in _uow.Subscriptions.GetAll().Where(x => x.client_id == id).ToList())
                _uow.Subscriptions.Delete(s.subscription_id);

            _uow.Clients.Delete(id);
            _uow.Save();
        }
    }
}