using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SWD392_OnlineIngredientSystem.Filters
{
    /// <summary>
    /// Attribute dùng để bảo vệ các Controller/Action, 
    /// yêu cầu người dùng phải đăng nhập (có UserId trong Session).
    /// </summary>
    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            if (session.GetInt32("UserId") == null)
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }
        }
    }
}
