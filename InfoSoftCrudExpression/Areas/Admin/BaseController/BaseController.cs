using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (User.Identity.IsAuthenticated)
            {
                ViewBag.Username = User.Identity.Name;
            }
            else
            {
                ViewBag.Username = "Guest";
            }

            base.OnActionExecuting(context);
        }
    }
}
