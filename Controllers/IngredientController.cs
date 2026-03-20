using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SWD392_OnlineIngredientSystem.Filters;
using SWD392_OnlineIngredientSystem.Models;
using SWD392_OnlineIngredientSystem.Services;

namespace SWD392_OnlineIngredientSystem.Controllers
{
    [RequireLogin]
    public class IngredientController : Controller
    {
        private readonly IIngredientService _ingredientService;
        private readonly BakingIngredientShop2Context _context;

        public IngredientController(IIngredientService ingredientService, BakingIngredientShop2Context context)
        {
            _ingredientService = ingredientService;
            _context = context;
        }

        // GET: /Ingredient
        public IActionResult Index(string? keyword, int? categoryId)
        {
            var ingredients = _ingredientService.Search(keyword, categoryId);
            ViewBag.Categories = new SelectList(_context.Categories, "Categoryid", "Name", categoryId);
            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.Role = HttpContext.Session.GetString("Role");
            return View(ingredients);
        }

        // GET: /Ingredient/Create
        [RequireRole("Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Categoryid", "Name");
            return View();
        }

        // POST: /Ingredient/Create
        [HttpPost]
        [RequireRole("Admin")]
        public IActionResult Create(Ingredient ingredient, IFormFile? imageFile)
        {
            _ingredientService.Save(ingredient, imageFile);
            TempData["success"] = "Thêm nguyên liệu thành công!";
            return RedirectToAction("Index");
        }

        // GET: /Ingredient/Edit/5
        [RequireRole("Admin")]
        public IActionResult Edit(int id)
        {
            var ingredient = _ingredientService.GetById(id);
            if (ingredient == null) return NotFound();
            ViewBag.Categories = new SelectList(_context.Categories, "Categoryid", "Name", ingredient.Categoryid);
            return View(ingredient);
        }

        // POST: /Ingredient/Edit/5
        [HttpPost]
        [RequireRole("Admin")]
        public IActionResult Edit(int id, Ingredient ingredient, IFormFile? imageFile)
        {
            _ingredientService.Update(id, ingredient, imageFile);
            TempData["success"] = "Cập nhật nguyên liệu thành công!";
            return RedirectToAction("Index");
        }

        // GET: /Ingredient/Detail/5
        public IActionResult Detail(int id)
        {
            var ingredient = _ingredientService.GetById(id);
            if (ingredient == null) return NotFound();
            return View(ingredient);
        }

        // GET: /Ingredient/Delete/5
        [RequireRole("Admin")]
        public IActionResult Delete(int id)
        {
            _ingredientService.Delete(id);
            TempData["success"] = "Xóa nguyên liệu thành công!";
            return RedirectToAction("Index");
        }
    }
}
