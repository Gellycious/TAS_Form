using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TARF_System.Startup))]
namespace TARF_System
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
