using Microsoft.AspNetCore.Hosting;

[assembly: HostingStartup(typeof(WorkAround.Areas.Identity.IdentityHostingStartup))]
namespace WorkAround.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}