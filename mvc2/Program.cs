namespace mvc2
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Routing.Constraints;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using WebApplication = Microsoft.AspNetCore.Builder.WebApplication;
   
        public class Program
        {
            public static void Main(string[] args)
            {
                //(args).Build().Run();
                var WepApplicationBuilder = WebApplication.CreateBuilder();

                #region ConfigureServices
                WepApplicationBuilder.Services.AddControllersWithViews();
                #endregion
                var app = WepApplicationBuilder.Build();

                #region Configure
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }

                app.UseRouting();
                app.UseStaticFiles();

                app.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Hello World!");
                });

                //baseUrl/movies/GetMovie/10
                app.MapControllerRoute(
                    name: "Default",
                    pattern: "{controller=Movies}/{action=Index}/{id:int?}"
                    // defaults: new { action = "Index" , controller = "Movies" },
                    //  constraints: new { id = @"\d{2}" }
                    );

                // app.MapGet("/Index", () => "Hello from Index!");
                //app.MapGet("/X{name}", async context =>
                //{
                //  //  var Name = context.GetRouteValue("name");

                //    await context.Response.WriteAsync($"Hello {context.Request.RouteValues["name"]}!");
                //});

                #endregion
                app.Run();
            app.UseStaticFiles();
            }
        }
    }