using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(TAS_Form.Startup))]
namespace TAS_Form
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
