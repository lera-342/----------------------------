using System;

namespace Interfaces
{
    public class ReportModel
    {
        public int ID_клиента { get; set; }
        public string ФИО_клиента { get; set; }
        public int Количество_абонементов { get; set; }
        public decimal Общая_сумма { get; set; }
        public DateTime Первый_абонемент { get; set; }
        public DateTime Последний_абонемент { get; set; }
    }
}