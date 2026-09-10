using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace pg_findar
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Application startup logic
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            // Session start logic
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // Begin request logic
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            // Authentication logic
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            // Error handling logic
        }

        protected void Session_End(object sender, EventArgs e)
        {
            // Session end logic
        }

        protected void Application_End(object sender, EventArgs e)
        {
            // Application end logic
        }
    }
}
