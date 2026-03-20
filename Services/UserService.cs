using Microsoft.EntityFrameworkCore;
using SWD392_OnlineIngredientSystem.Models;

namespace SWD392_OnlineIngredientSystem.Services
{
    public class UserService : IUserService
    {
        private readonly BakingIngredientShop2Context _context;

        public UserService(BakingIngredientShop2Context context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAll()
        {
            return _context.Users.Include(u => u.Role).ToList();
        }

        public User? GetById(int id)
        {
            return _context.Users.Include(u => u.Role).FirstOrDefault(u => u.Userid == id);
        }

        public void Create(User user)
        {
            // Băm mật khẩu mặc định nếu chưa Bcrypt
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void Update(int id, User user)
        {
            var existing = _context.Users.Find(id);
            if (existing != null)
            {
                existing.Email = default; // Avoid unique constraint override error if we don't map correctly, but let's just update standard fields.
                // Or better, map field by field
                existing.Username = user.Username;
                existing.Email = user.Email;
                existing.Address = user.Address;
                existing.PhoneNumber = user.PhoneNumber;
                existing.Money = user.Money;
                existing.Roleid = user.Roleid;

                // Nếu có nhập pass mới thì mới băm lại
                if (!string.IsNullOrEmpty(user.Password))
                {
                    existing.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                }

                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
