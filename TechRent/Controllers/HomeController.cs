using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechRent.Data;
using TechRent.Models.Entities;

namespace TechRent.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // �������� ������������ � �������� � ��������� �� ������������
            // ������������ = ������� ������� + ���������� ������������
            var equipmentWithStats = await _context.Equipments
                .Include(e => e.Reviews)
                .Include(e => e.Bookings)
                .Select(e => new
                {
                    Equipment = e,
                    AverageRating = e.Reviews.Any(r => r.IsApproved) ? e.Reviews.Where(r => r.IsApproved).Average(r => r.Rating) : 0,
                    ReviewCount = e.Reviews.Count(r => r.IsApproved),
                    BookingCount = e.Bookings.Count(b => b.Status == "������������" || b.Status == "���������")
                })
                .ToListAsync();

            // ��������� �� ���������������� ��������:
            // 70% �� �������� �������� + 30% �� ���������� ������������
            var popularEquipment = equipmentWithStats
                .OrderByDescending(e => (e.AverageRating * 0.7) + (Math.Min(e.BookingCount, 100) / 100.0 * 5 * 0.3))
                .ThenByDescending(e => e.BookingCount)
                .Select(e => e.Equipment)
                .Take(8) // ����� ���-8 ���������� �������
                .ToList();

            return View(popularEquipment);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult TestData()
        {
            // �������� ����� ��� ��������� ������
            var equipment = _context.Equipments.ToList();
            var reviews = _context.Reviews.ToList();

            ViewBag.EquipmentCount = equipment.Count;
            ViewBag.ReviewsCount = reviews.Count;

            return Content($"���� ������ ��������: {ViewBag.EquipmentCount} ������ ������������ � {ViewBag.ReviewsCount} �������. " +
                           $"�������� �����: admin@techrent.com / Admin123! ; " +
                           $"�������� ������������: user@example.com / User123!");
        }
    }
}