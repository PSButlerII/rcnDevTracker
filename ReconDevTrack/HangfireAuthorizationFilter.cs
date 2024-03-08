using Hangfire.Dashboard;
using System.Collections;
using System.Collections.Generic;

namespace ReconDevTrack
{
    internal class HangfireAuthorizationFilter: IDashboardAuthorizationFilter
    {
        
        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            if (httpContext == null)
            {
                // If we can't get the context, or the user isn't authenticated, deny access.
                return false;
            }

            if (httpContext.User.IsInRole("Administrator") || httpContext.User.IsInRole("Manager"))
            {
                // Allow access if the user is in the "Administrator" or "Manager" role.
                return true;
            }

            // Otherwise, deny access.
            return false;
        }
        

        public IEnumerator GetEnumerator()
        {
            throw new NotImplementedException();
        }
    }
}