using cldv_pt2_tryagain.Data;
using cldv_pt2_tryagain.Models;
using cldv_pt2_tryagain.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace cldv_pt2_tryagain.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult MyWork()
        {
            var craftworks = _context.Craftworks.ToList(); // Fetch all craftworks from the database
            return View(craftworks);
        }

        [HttpPost]
        public IActionResult AddToCart(int id, int quantity)
        {
            // Retrieve the selected craftwork
            var craftwork = _context.Craftworks.FirstOrDefault(c => c.Id == id);

            if (craftwork == null)
            {
                return NotFound();
            }

            // Create a new cart item
            var cartItem = new CartItem
            {
                CraftworkId = craftwork.Id,
                Quantity = quantity,
                Price = craftwork.Price,
                UserId = HttpContext.Session.GetString("UserId") // Update to use HttpContext.Session
            };

            // Add the cart item to the database
            _context.CartItems.Add(cartItem);
            _context.SaveChanges();

            return RedirectToAction("Index", "Cart"); // Redirect to cart or any other appropriate action
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
