using System.Text.Json;
using SWD392_OnlineIngredientSystem.Models;

namespace SWD392_OnlineIngredientSystem.Services
{
    public class CartItem
    {
        public Ingredient Ingredient { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal TotalPrice => Ingredient.Price * Quantity;
    }

    public class CartService : ICartService
    {
        private const string CartKey = "Cart";

        public List<CartItem> GetCart(ISession session)
        {
            var json = session.GetString(CartKey);
            return json == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json)!;
        }

        private void SaveCart(ISession session, List<CartItem> cart)
        {
            session.SetString(CartKey, JsonSerializer.Serialize(cart));
        }

        public void AddToCart(ISession session, Ingredient ingredient, int quantity)
        {
            var cart = GetCart(session);
            var item = cart.FirstOrDefault(c => c.Ingredient.Ingredientid == ingredient.Ingredientid);
            if (item != null)
                item.Quantity += quantity;
            else
                cart.Add(new CartItem { Ingredient = ingredient, Quantity = quantity });
            SaveCart(session, cart);
        }

        public void UpdateQuantity(ISession session, int ingredientId, int quantity)
        {
            var cart = GetCart(session);
            var item = cart.FirstOrDefault(c => c.Ingredient.Ingredientid == ingredientId);
            if (item != null) item.Quantity = quantity;
            SaveCart(session, cart);
        }

        public void RemoveFromCart(ISession session, int ingredientId)
        {
            var cart = GetCart(session);
            cart.RemoveAll(c => c.Ingredient.Ingredientid == ingredientId);
            SaveCart(session, cart);
        }

        public decimal CalculateTotal(ISession session)
        {
            return GetCart(session).Sum(c => c.TotalPrice);
        }

        public void ClearCart(ISession session)
        {
            session.Remove(CartKey);
        }
    }
}
