using System;
using System.Web.Http;
using _07_WebAPI_Intro.App_Start;

namespace _07_WebAPI_Intro
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}