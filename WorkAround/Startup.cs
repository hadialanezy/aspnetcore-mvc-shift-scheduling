using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Apis.Auth.AspNetCore3;
using Microsoft.AspNetCore.Authentication.Cookies;
using WorkAround.Data;
using WorkAround.Models;

namespace WorkAround
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));
            services.AddDatabaseDeveloperPageExceptionFilter();

            services.AddDefaultIdentity<Employee>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();

            //services.AddAuthentication(o =>
            //    {
            //        // This forces challenge results to be handled by Google OpenID Handler, so there's no
            //        // need to add an AccountController that emits challenges for Login.
            //        //o.DefaultChallengeScheme = GoogleOpenIdConnectDefaults.AuthenticationScheme;
            //        // This forces forbid results to be handled by Google OpenID Handler, which checks if
            //        // extra scopes are required and does automatic incremental auth.
            //        //o.DefaultForbidScheme = GoogleOpenIdConnectDefaults.AuthenticationScheme;
            //        // Default scheme that will handle everything else.
            //        // Once a user is authenticated, the OAuth2 token info is stored in cookies.
            //        //o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            //    })
                services.AddAuthentication()
                .AddCookie()
                .AddGoogle(opts =>
                {
                    //opts.ClientId = "11920980241-84mg711hgs5clpk1b11d9bqpkb0srm75.apps.googleusercontent.com";
                    //opts.ClientSecret = "k9SVMw0JLRPg6uZM0_992DOp";
                    //opts.GetClaimsFromUserInfoEndpoint = true;
                    opts.ClientId = Configuration.GetSection("GoogleAuth")["ClientId"];
                    opts.ClientSecret = Configuration.GetSection("GoogleAuth")["ClientSecretId"];
                    opts.SaveTokens = true;
                    opts.Scope.Add("https://www.googleapis.com/auth/calendar.readonly");
                    //opts.SignInScheme = IdentityConstants.ExternalScheme;

                    //opts.Events.OnCreatingTicket = ctx =>
                    //{
                    //    return Task.CompletedTask;
                    //};
                });

            services.AddControllersWithViews();

            services.AddRazorPages(options =>
            {
                options.Conventions.AuthorizeFolder("/Account/Manage");
                options.Conventions.AuthorizePage("/Account/Logout");
                options.Conventions.AuthorizePage("/MyClaims");
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(Configuration.GetSection("SyncFusion")["License"]);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });
        }
    }
}
