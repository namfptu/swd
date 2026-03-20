using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SWD392_OnlineIngredientSystem.Filters;
using SWD392_OnlineIngredientSystem.Models;
using SWD392_OnlineIngredientSystem.Services;

namespace SWD392_OnlineIngredientSystem.Controllers
{
    [RequireLogin]
    [RequireRole("Customer")]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly BakingIngredientShop2Context _context;

        public CartController(ICartService cartService, BakingIngredientShop2Context context)
        {
            _cartService = cartService;
            _context = context;
        }

        // GET: /Cart
        public IActionResult Index()
        {
            var cart = _cartService.GetCart(HttpContext.Session);
            var ingredients = _context.Ingredients.Include(i => i.Category).ToList();
            ViewBag.Ingredients = ingredients;
            ViewBag.TotalAmount = _cartService.CalculateTotal(HttpContext.Session);

            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var user = _context.Users.Find(userId);
            ViewBag.CurrentBalance = user?.Money ?? 0;

            return View(cart);
        }

        // POST: /Cart/Add
        [HttpPost]
        public IActionResult Add(int ingredientId, int quantity)
        {
            if (quantity <= 0) return RedirectToAction("Index");

            var ingredient = _context.Ingredients.Find(ingredientId);
            if (ingredient != null)
            {
                if (quantity > ingredient.Quantity)
                {
                    TempData["error"] = $"Số lượng tồn kho của {ingredient.Name} không đủ!";
                    return RedirectToAction("Index", "Ingredient");
                }

                _cartService.AddToCart(HttpContext.Session, ingredient, quantity);
                TempData["message"] = $"✔️ {ingredient.Name} đã được thêm vào giỏ!";
            }
            return RedirectToAction("Index", "Ingredient");
        }

        // POST: /Cart/Update
        [HttpPost]
        public IActionResult Update(int ingredientId, int quantity)
        {
            if (quantity <= 0) return RedirectToAction("Index");

            var ingredient = _context.Ingredients.Find(ingredientId);
            if (ingredient != null && quantity > ingredient.Quantity)
            {
                TempData["error"] = $"Số lượng tồn kho của {ingredient.Name} chỉ còn {ingredient.Quantity}!";
                return RedirectToAction("Index");
            }

            _cartService.UpdateQuantity(HttpContext.Session, ingredientId, quantity);
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        public IActionResult Remove(int ingredientId)
        {
            _cartService.RemoveFromCart(HttpContext.Session, ingredientId);
            return RedirectToAction("Index");
        }

        // POST: /Cart/Purchase
        [HttpPost]
        public IActionResult Purchase()
        {
            // Lấy user từ session
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var user = _context.Users.Find(userId);
            if (user == null) { TempData["error"] = "Chưa đăng nhập."; return RedirectToAction("Index"); }

            var cart = _cartService.GetCart(HttpContext.Session);
            var total = _cartService.CalculateTotal(HttpContext.Session);

            // Kiểm tra tồn kho trước khi thanh toán
            foreach (var item in cart)
            {
                var ingredient = _context.Ingredients.Find(item.Ingredient.Ingredientid);
                if (ingredient == null || item.Quantity > ingredient.Quantity)
                {
                    TempData["error"] = $"Sản phẩm {item.Ingredient.Name} không đủ số lượng trong kho!";
                    return RedirectToAction("Index");
                }
            }

            if ((decimal)(user.Money ?? 0) < total)
            {
                TempData["error"] = "Số dư không đủ!";
                return RedirectToAction("Index");
            }

            // Tạo Order
            var order = new Order
            {
                Userid = userId,
                Orderdate = DateTime.Now,
                Totalamount = total,
                Orderdetails = cart.Select(c => new Orderdetail
                {
                    Ingredientid = c.Ingredient.Ingredientid,
                    Quantity = c.Quantity,
                    Price = c.Ingredient.Price
                }).ToList()
            };

            // Trừ kho và tiền
            foreach (var item in cart)
            {
                var ingredient = _context.Ingredients.Find(item.Ingredient.Ingredientid);
                if (ingredient != null) ingredient.Quantity -= item.Quantity;
            }

            user.Money -= (double)total;

            _context.Orders.Add(order);
            _context.SaveChanges();
            _cartService.ClearCart(HttpContext.Session);

            TempData["message"] = "✅ Thanh toán thành công!";
            return RedirectToAction("Index");
        }

        // POST: /Cart/TopUp
        [HttpPost]
        public IActionResult TopUp()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.Money = (user.Money ?? 0) + 1000000; // Nạp 1 củ để test
                _context.SaveChanges();
                TempData["message"] = "💰 Đã nạp thành công 1,000,000 VNĐ vào tài khoản để test!";
            }
            return RedirectToAction("Index", "Cart");
        }
    }
}
