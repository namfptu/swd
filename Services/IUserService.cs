using SWD392_OnlineIngredientSystem.Models;

namespace SWD392_OnlineIngredientSystem.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        void Create(User user);
        void Update(int id, User user);
        void Delete(int id);
    }
}
