using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SWD392_OnlineIngredientSystem.Filters;
using SWD392_OnlineIngredientSystem.Models;
using SWD392_OnlineIngredientSystem.Services;

namespace SWD392_OnlineIngredientSystem.Controllers
{
    [RequireLogin]
    [RequireRole("Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly BakingIngredientShop2Context _context;

        public UserController(IUserService userService, BakingIngredientShop2Context context)
        {
            _userService = userService;
            _context = context;
        }

        // GET: /User
        public IActionResult Index()
        {
            var users = _userService.GetAll();
            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.Role = HttpContext.Session.GetString("Role");
            return View(users);
        }

        // GET: /User/Create
        public IActionResult Create()
        {
            ViewBag.Roles = new SelectList(_context.Roles, "Roleid", "Rolename");
            return View();
        }

        // POST: /User/Create
        [HttpPost]
        public IActionResult Create(User user)
        {
            if (_context.Users.Any(u => u.Username == user.Username))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
                ViewBag.Roles = new SelectList(_context.Roles, "Roleid", "Rolename");
                return View(user);
            }

            _userService.Create(user);
            TempData["success"] = "Thêm người dùng thành công!";
            return RedirectToAction("Index");
        }

        // GET: /User/Edit/5
        public IActionResult Edit(int id)
        {
            var user = _userService.GetById(id);
            if (user == null) return NotFound();
            ViewBag.Roles = new SelectList(_context.Roles, "Roleid", "Rolename", user.Roleid);
            return View(user);
        }

        // POST: /User/Edit/5
        [HttpPost]
        public IActionResult Edit(int id, User user)
        {
            _userService.Update(id, user);
            TempData["success"] = "Cập nhật người dùng thành công!";
            return RedirectToAction("Index");
        }

        // GET: /User/Delete/5
        public IActionResult Delete(int id)
        {
            _userService.Delete(id);
            TempData["success"] = "Xóa người dùng thành công!";
            return RedirectToAction("Index");
        }
    }
}
