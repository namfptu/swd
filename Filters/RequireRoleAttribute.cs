using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SWD392_OnlineIngredientSystem.Filters
{
    public class RequireRoleAttribute : ActionFilterAttribute
    {
        private readonly string _requiredRole;

        public RequireRoleAttribute(string requiredRole)
        {
            _requiredRole = requiredRole;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = context.HttpContext.Session.GetString("Role");
            if (role != _requiredRole)
            {
                // Nếu không đúng Role, đẩy về trang AccessDenied hoặc trang chủ
                context.Result = new RedirectToActionResult("Index", "Ingredient", new { error = "AccessDenied" });
            }
        }
    }
}
