using SWD392_OnlineIngredientSystem.Models;

namespace SWD392_OnlineIngredientSystem.Services
{
    public interface IIngredientService
    {
        IEnumerable<Ingredient> GetAll();
        IEnumerable<Ingredient> Search(string? keyword, int? categoryId);
        Ingredient? GetById(int id);
        void Save(Ingredient ingredient, IFormFile? imageFile);
        void Update(int id, Ingredient ingredient, IFormFile? imageFile);
        void Delete(int id);
    }
}
