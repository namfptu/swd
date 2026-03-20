using SWD392_OnlineIngredientSystem.Models;

namespace SWD392_OnlineIngredientSystem.Services
{
    public interface ICartService
    {
        List<CartItem> GetCart(ISession session);
        void AddToCart(ISession session, Ingredient ingredient, int quantity);
        void UpdateQuantity(ISession session, int ingredientId, int quantity);
        void RemoveFromCart(ISession session, int ingredientId);
        decimal CalculateTotal(ISession session);
        void ClearCart(ISession session);
    }
}
