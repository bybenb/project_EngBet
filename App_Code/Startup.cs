using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Casa_de_Apostas.Startup))]
namespace Casa_de_Apostas
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
