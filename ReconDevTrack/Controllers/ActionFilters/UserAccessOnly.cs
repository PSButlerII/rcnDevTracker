using Microsoft.AspNetCore.Mvc;
using ReconDevTrack.Areas.Identity.Data;

namespace ReconDevTrack.Controllers.ActionFilters
{
    /// <summary>
    ///  
    /// </summary>
    public class UserAccessOnly : Microsoft.AspNetCore.Mvc.Filters.ActionFilterAttribute, Microsoft.AspNetCore.Mvc.Filters.IActionFilter
    {
        private readonly ReconDevTrackUser _dal;
        public UserAccessOnly(ReconDevTrackUser dal)
        {
            _dal = dal;
        }


        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            if (context.RouteData.Values.ContainsKey("id"))
            {
                int id = int.Parse((string)context.RouteData.Values["id"]);
                if (context.HttpContext.User != null)
                {
                    var username = context.HttpContext.User.Identity.Name;
                    if (username != null)
                    {
                        var myevent = _dal.Events.FirstOrDefault(x => x.Id == id);
                        if (myevent.User != null)
                        {
                            if (myevent.User.UserName != username)
                            {
                                context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "Home", action = "NotFound" }));
                            }
                        }
                    }

                }
            }
        }






    }
}
