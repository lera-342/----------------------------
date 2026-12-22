using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Interfaces
{
    public class clientdto
    {
        public int id { get; set; }
        [DisplayName("ФИО клиента")]
        public string fullname { get; set; }
        [DisplayName("Дата рождения")]
        public DateTime birthdate { get; set; }
        [DisplayName("Контакты")]
        public string contact { get; set; }
        [DisplayName("Пол")]
        public string gender { get; set; }
    }
}
