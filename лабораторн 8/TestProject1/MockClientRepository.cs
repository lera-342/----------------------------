using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Interfaces;
using Domain;

namespace TestProject1
{
    public static class MockClientRepository
    {
        public static List<client> clients => new List<client>()
        {
            new client() { client_id = 1, full_name = "Иванов Иван", birth_date = new System.DateTime(1990, 1, 1), contacts="ivanov@mail.ru",gender = "M" },
            new client() { client_id = 2, full_name = "Петрова Анна", birth_date = new System.DateTime(2015, 5, 5), contacts="petrova@mail.ru", gender = "W" }
        };
        public static Mock<IRepository<client>> GetMock()
        {
            var mock = new Mock<IRepository<client>>();

            
            mock.Setup(m => m.GetAll()).Returns(() => clients);

            
            mock.Setup(m => m.Get(It.IsAny<int>()))
                .Returns((int id) => clients.FirstOrDefault(o => o.client_id == id));

            
            mock.Setup(m => m.Create(It.IsAny<client>())).Callback(() => { return; });
            mock.Setup(m => m.Update(It.IsAny<client>())).Callback(() => { return; });
            mock.Setup(m => m.Delete(It.IsAny<int>())).Callback(() => { return; });

            return mock;
        }
    }
}
