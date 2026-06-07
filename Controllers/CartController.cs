using Microsoft.AspNetCore.Mvc;
using EcommerceWebsite.Data;

namespace EcommerceWebsite.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cartItems = _context.CartItems.ToList();

            return View(cartItems);
        }
        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.Find(id);

            if (item == null)
            {
                return NotFound();
            }

            _context.CartItems.Remove(item);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}