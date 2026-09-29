<%@ Application Language="C#" %>

<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup
        System.Diagnostics.Debug.WriteLine("PG Finder application started");
    }

    void Application_End(object sender, EventArgs e)
    {
        // Code that runs on application shutdown
        System.Diagnostics.Debug.WriteLine("PG Finder application ended");
    }

    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs
        Exception ex = Server.GetLastError();
        if (ex != null)
        {
            System.Diagnostics.Debug.WriteLine("Application Error: " + ex.Message);
        }
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started
    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends
    }

</script>
