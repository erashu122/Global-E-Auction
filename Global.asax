<%@ Application Language="C#" %>

<script RunAt="server">
    void Application_PreSendRequestHeaders()
    {
        if (HttpContext.Current != null)
        {
            var headers = HttpContext.Current.Response.Headers;

            headers.Remove("X-Powered-By");
            if (!IsPublicAsset(HttpContext.Current.Request))
            {
                headers.Remove("ETag");
                headers.Remove("Last-Modified");
                headers.Remove("Accept-Ranges");
            }
        }
    }
    void Application_Start(object sender, EventArgs e)
    {

        // Code that runs on application startup

    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        try
        {
            Exception ex = Server.GetLastError();

            NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

            if (ex != null)
            {
                // Complete exception details
                logger.Error(ex, "Unhandled Application Error");

                Exception actualException = ex;

                // Get inner exception if available
                while (actualException.InnerException != null)
                {
                    actualException = actualException.InnerException;
                }

                // Get exact line number and file information
                System.Diagnostics.StackTrace st =
                    new System.Diagnostics.StackTrace(actualException, true);

                System.Diagnostics.StackFrame frame = null;

                System.Diagnostics.StackFrame[] frames = st.GetFrames();

                if (frames != null)
                {
                    frame = frames.FirstOrDefault(
                        f => f.GetFileLineNumber() > 0
                    );
                }

                string fileName = "";
                string methodName = "";
                int lineNumber = 0;

                if (frame != null)
                {
                    fileName = frame.GetFileName();
                    lineNumber = frame.GetFileLineNumber();

                    methodName = frame.GetMethod() != null
                        ? frame.GetMethod().Name
                        : "";
                }

                logger.Error("Error Message: " + actualException.Message);
                logger.Error("Error Type: " + actualException.GetType().FullName);
                logger.Error("File Name: " + fileName);
                logger.Error("Method Name: " + methodName);
                logger.Error("Line Number: " + lineNumber);
                logger.Error("Stack Trace: " + actualException.StackTrace);

                if (ex is HttpUnhandledException && ex.InnerException != null)
                {
                    Server.ClearError();

                    string alertScript = "<script type=\"text/javascript\">alert('Invalid or tampered action detected. Please try again.'); window.location = window.location.href;</scr" + "ipt>";


                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.Write(alertScript);
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    Server.ClearError();

                    Context.Items["ErrorMessage"] = actualException.Message;
                    Context.Items["StackTrace"] = actualException.StackTrace;
                    Context.Items["FileName"] = fileName;
                    Context.Items["LineNumber"] = lineNumber;
                    Context.Items["MethodName"] = methodName;

                    Server.Transfer("ErrorPage.aspx");
                }
            }
        }
        catch (Exception loggingException)
        {
            // Avoid silently swallowing errors
            NLog.LogManager.GetCurrentClassLogger()
                .Error(loggingException, "Error inside Application_Error");
        }
    }




    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }
    void Application_BeginRequest(object sender, EventArgs e)
    {

        var request = HttpContext.Current.Request;
        bool publicAsset = IsPublicAsset(request);
        var cache = HttpContext.Current.Response.Cache;
        if (!publicAsset)
        {
            cache.SetCacheability(HttpCacheability.NoCache);
            cache.SetNoStore();
            cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
        }

        if (request.HttpMethod == "GET")
        {
            // Only block these specific keys in the query string
            string[] forbiddenKeys = new[] {
            "__VIEWSTATE", "__EVENTVALIDATION", "__VIEWSTATEGENERATOR",
            "__EVENTTARGET", "__EVENTARGUMENT"
            };

            foreach (string key in forbiddenKeys)
            {
                if (!string.IsNullOrEmpty(request.QueryString[key]))
                {
                    // Block the request
                    HttpContext.Current.Response.StatusCode = 400;
                    HttpContext.Current.Response.StatusDescription = "Blocked dangerous query string key";
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }
            }
        }
        string userAgent = HttpContext.Current.Request.UserAgent;

        if (!string.IsNullOrEmpty(userAgent))
        {
            // Check if the user agent indicates a Windows version earlier than Windows 8
            if (IsOlderWindowsVersion(userAgent))
            {
                // Redirect to an error page or display a custom block message
                HttpContext.Current.Response.Redirect("/Blocked.html");
            }
        }


        if (!publicAsset)
        {
            CreateCookiesSameSite(request.Cookies.AllKeys.ToList());
        }
    }

    private static bool IsPublicAsset(HttpRequest request)
    {
        if (request.HttpMethod != "GET" && request.HttpMethod != "HEAD")
            return false;

        string path = request.AppRelativeCurrentExecutionFilePath;
        if (!(path.StartsWith("~/resources/", StringComparison.OrdinalIgnoreCase) ||
              path.StartsWith("~/style/", StringComparison.OrdinalIgnoreCase) ||
              path.StartsWith("~/assets/", StringComparison.OrdinalIgnoreCase) ||
              path.StartsWith("~/Scripts/", StringComparison.OrdinalIgnoreCase) ||
              path.StartsWith("~/1.2.2/", StringComparison.OrdinalIgnoreCase)))
            return false;

        switch (System.IO.Path.GetExtension(path).ToLowerInvariant())
        {
            case ".css": case ".js": case ".woff": case ".woff2": case ".ttf":
            case ".png": case ".jpg": case ".jpeg": case ".gif": case ".webp":
            case ".svg": case ".ico":
                return true;
            default:
                return false;
        }
    }
    void Application_EndRequest(object sender, EventArgs e)
    {
        // Check if the status code is 403
        if (Response.StatusCode == 403)
        {
            Response.Clear();
            Response.StatusCode = 404;
            Response.StatusDescription = "Not Found";
            Response.End();
        }
    }
    /// <summary>
    /// CreateCookiesSameSite 
    /// </summary>
    /// <param name="cookiesName"></param>
    private void CreateCookiesSameSite(List<string> cookiesName)
    {
        foreach (var name in cookiesName)
        {
            HttpCookie Cookie = HttpContext.Current.Request.Cookies[name];

            if (Cookie != null)
            {
                // Modify the SameSite attribute (Lax, Strict, or None)
                Cookie.SameSite = SameSiteMode.Strict; // You can change this to Lax, Strict, or None

                // Mark the cookie as HttpOnly to prevent access via JavaScript
                Cookie.HttpOnly = true;

                // Ensure the cookie is sent over HTTPS
                Cookie.Secure = true;

                // Add the modified cookie back to the response
                Response.Cookies.Set(Cookie);
            }
        }
    }

    private bool IsOlderWindowsVersion(string userAgent)
    {
        if (userAgent.Contains("Windows NT 6.1") || // Windows 7
        userAgent.Contains("Windows NT 6.0") || // Windows Vista
        userAgent.Contains("Windows NT 5.") || Environment.OSVersion.Version.ToString().StartsWith("6.1"))   // Windows XP
        {
            return true; // Older than Windows 8
        }

        // Allow Windows 8 and higher
        return false;
    }
</script>
