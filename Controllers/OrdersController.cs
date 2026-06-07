using Microsoft.AspNetCore.Mvc;
using EcommerceWebsite.Data;

namespace EcommerceWebsite.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = _context.Orders.ToList();

            return View(orders);
        }
        public IActionResult Details(int id)
        {
            var details = _context.OrderDetails
                                  .Where(x => x.OrderId == id)
                                  .ToList();

            return View(details);
        }
        public IActionResult MyOrders()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            var orders = _context.Orders
                                 .Where(x => x.UserEmail == email)
                                 .ToList();

            return View(orders);
        }
    }
}