using BLL;
using Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace WebApplication2.Controllers
{
    public class SubscriptionsController : Controller
    { 
        ISubscriptionService _subscriptionService;
        IClientService _clientService;
        public SubscriptionsController(ISubscriptionService subscriptionService, IClientService clientService)
        {
            _subscriptionService = subscriptionService;
            _clientService = clientService;

        }
        public IActionResult Index()
        { 
            var subscriptions= _subscriptionService.GetAll().OrderBy(c => c.id);
            return View(subscriptions);
        } 
        public IActionResult Create()
        {
            ViewBag.Clients = new SelectList(_clientService.GetAll(), "id", "fullname");
            return View();
        }
        [HttpPost]
        public IActionResult Create(subscriptiondto model)
        {
            _subscriptionService.Add(model);
            return RedirectToAction("Index") ;
        }
        public IActionResult Edit(int id)//Показать форму  с уже заполненными данными get
        {
            var subscription = _subscriptionService.GetAll().FirstOrDefault(c => c.id == id);

            if (subscription == null)
            {
                return NotFound();
            }
            ViewBag.Clients = new SelectList(_clientService.GetAll(), "id", "fullname", subscription.client_id);


            return View(subscription);
        }
        [HttpPost]
        public IActionResult Edit(subscriptiondto model)
        {
            _subscriptionService.Update(model);

            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {

            _subscriptionService.Delete(id);

            return RedirectToAction("Index");
        }
        public IActionResult Calculate(int id)
        {
            var subscription = _subscriptionService.GetAll().FirstOrDefault(s => s.id == id);

            if (subscription != null)
            {
                // Вызываем ваш старый метод, который считает и СОХРАНЯЕТ результат в БД
                _subscriptionService.Calculcost(
                    id,
                    subscription.cost ?? 0,
                    subscription.total_class ?? 0
                );
            }

            return RedirectToAction("Index");
        }
        // Метод для расчета стоимости по нажатию кнопки в таблице
        

    }
}
