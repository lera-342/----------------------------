using BLL;
using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace WebApplication2.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IClientService _clientService;

        public ReportsController(ISubscriptionService subscriptionService, IClientService clientService)
        {
            _subscriptionService = subscriptionService;
            _clientService = clientService;
        }

        // ОТЧЕТ 1: Клиенты с суммой > 5000
        public IActionResult Index()
        {
            // Получаем данные из BLL (возвращается список объектов)
            var reportData = _subscriptionService.GetClientsSumOver5000();

            // Передаем данные в представление
            return View(reportData);
        }

        // ОТЧЕТ 2: Социальная скидка для выбранного клиента
        public IActionResult SocialDiscount()
        {
            // Загружаем список клиентов для выпадающего списка
            ViewBag.Clients = new SelectList(_clientService.GetAll(), "id", "fullname");
            return View();
        }

        [HttpPost]
        public IActionResult SocialDiscount(int clientId)
        {
            // Считаем скидку для выбранного клиента
            decimal discount = _subscriptionService.GetSocialDiscount(clientId);

            // Сохраняем в ViewBag, чтобы вывести на странице
            ViewBag.SelectedClientId = clientId;
            ViewBag.Discount = discount;

            // Снова загружаем список, чтобы выпадающий список не пропал
            ViewBag.Clients = new SelectList(_clientService.GetAll(), "id", "fullname", clientId);

            return View();
        }
    }
}