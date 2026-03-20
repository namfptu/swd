using Microsoft.EntityFrameworkCore;
using SWD392_OnlineIngredientSystem.Models;

namespace SWD392_OnlineIngredientSystem.Services
{
    public class IngredientService : IIngredientService
    {
        private readonly BakingIngredientShop2Context _context;
        private readonly IWebHostEnvironment _env;

        public IngredientService(BakingIngredientShop2Context context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IEnumerable<Ingredient> GetAll()
            => _context.Ingredients.Include(i => i.Category).ToList();

        public IEnumerable<Ingredient> Search(string? keyword, int? categoryId)
        {
            var query = _context.Ingredients.Include(i => i.Category).AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(i => i.Name.Contains(keyword));
            if (categoryId.HasValue)
                query = query.Where(i => i.Categoryid == categoryId);
            return query.ToList();
        }

        public Ingredient? GetById(int id)
            => _context.Ingredients.Include(i => i.Category).FirstOrDefault(i => i.Ingredientid == id);

        public void Save(Ingredient ingredient, IFormFile? imageFile)
        {
            ingredient.Image = SaveImage(imageFile, ingredient.Image);
            _context.Ingredients.Add(ingredient);
            _context.SaveChanges();
        }

        public void Update(int id, Ingredient ingredient, IFormFile? imageFile)
        {
            var existing = _context.Ingredients.Find(id);
            if (existing == null) return;
            existing.Name = ingredient.Name;
            existing.Description = ingredient.Description;
            existing.Price = ingredient.Price;
            existing.Quantity = ingredient.Quantity;
            existing.Categoryid = ingredient.Categoryid;
            existing.Image = imageFile != null ? SaveImage(imageFile, null) : existing.Image;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var ingredient = _context.Ingredients.Find(id);
            if (ingredient != null)
            {
                _context.Ingredients.Remove(ingredient);
                _context.SaveChanges();
            }
        }

        private string? SaveImage(IFormFile? imageFile, string? currentImage)
        {
            if (imageFile == null || imageFile.Length == 0) return currentImage;
            var uploadDir = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadDir);
            var fileName = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{imageFile.FileName}";
            var filePath = Path.Combine(uploadDir, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            imageFile.CopyTo(stream);
            return $"/images/{fileName}";
        }
    }
}
