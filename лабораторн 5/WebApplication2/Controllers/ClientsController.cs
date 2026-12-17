using Domain;
using Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class ClientsController : Controller
    {
        IClientService _clientService;
        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }
        public IActionResult Index() //get 
        {
            var clients = _clientService.GetAll().OrderBy(c => c.id);//список клиентов dto 
            return View(clients);/* Название папки должно совпадать с названием контроллера Views/Clients Имя файла должно совпадать с названием метода 
                                  ищем файл Views/Clients/Index.cshtml нужно передать clients*/
        }
        public IActionResult Create()//Показать форму get 
        {
            // Просто возвращаем пустую HTML-страницу с формой
            return View();
        }
        [HttpPost]
        public IActionResult Create(clientdto model)//Сохранить данные post 
        {
            _clientService.Add(model);

            //возвращание пользователя на страницу со списком
            return RedirectToAction("Index");
        }
       
        public IActionResult Edit(int id)//показать форму с уже заполненными данными get
        {
            
            var client = _clientService.GetAll().FirstOrDefault(c => c.id == id);

            if (client == null)
            {
                return NotFound(); 
            }

            
            return View(client);
        }

        
        [HttpPost]
        public IActionResult Edit(clientdto model)// Принять измененные данные и сохранить post 
        {
            
            _clientService.Update(model);

            return RedirectToAction("Index");
        }
        
        public IActionResult Delete(int id)
        {
            
            _clientService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
