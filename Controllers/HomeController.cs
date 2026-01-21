using AgroTechShop.Data;
using AgroTechShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;
using System.IO;

namespace AgroTechShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string category = null, string search = null)
        {
            var machinesQuery = _context.Machines.AsQueryable();

            // Фильтрация по категории
            if (!string.IsNullOrEmpty(category))
            {
                machinesQuery = machinesQuery.Where(m => m.Category == category);
                ViewBag.SelectedCategory = category;
            }

            // Поиск
            if (!string.IsNullOrEmpty(search))
            {
                machinesQuery = machinesQuery.Where(m =>
                    m.Name.Contains(search) ||
                    m.Description.Contains(search));
                ViewBag.SearchTerm = search;
            }

            // Получаем список категорий для фильтра
            ViewBag.Categories = await _context.Machines
                .Select(m => m.Category)
                .Distinct()
                .ToListAsync();

            var machines = await machinesQuery.ToListAsync();
            return View(machines);
        }

        public async Task<IActionResult> Machine(int id)
        {
            var machine = await _context.Machines.FindAsync(id);

            if (machine == null)
            {
                return NotFound();
            }

            return View(machine);
        }

        [HttpPost]
        public async Task<IActionResult> Buy(int id)
        {
            var machine = await _context.Machines.FindAsync(id);

            if (machine == null)
            {
                return NotFound();
            }

            // Здесь можно добавить логику оформления покупки
            ViewBag.SuccessMessage = $"Вы успешно оформили заявку на покупку {machine.Name}";

            return View("Machine", machine);
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string name, string email, string message)
        {
            if (ModelState.IsValid)
            {
 
                ViewBag.Message = "Спасибо за обращение! Мы свяжемся с вами в ближайшее время.";
                return View();
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}