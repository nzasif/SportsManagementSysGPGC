using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SportsManagementSysGPGC.Startup))]
namespace SportsManagementSysGPGC
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
