using Microsoft.EntityFrameworkCore;
using Route.LC.BusinessLogic.Services.Classes;
using Route.LC.BusinessLogic.Services.Interfaces;
using Route.LC.DataAccess.Data.Contexts;
using Route.LC.DataAccess.Repositories.Classes;
using Route.LC.DataAccess.Repositories.Interfaces;

namespace Route.LC.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region DI Container
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //LifeTime [Objects] ==> AddScoped  , AddSingleton , AddTransient
            //builder.Services.AddScoped<ApplicationDbContext>();
            // AddDbContext ==> Allow di DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options => 
            {
                //options.UseSqlServer("ConnectionString");
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnectionString"]);
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnectionString"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString"));
            }); // by default it's Scoped

            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            // Ask you to create object from class imp IDepartmentRepository ==> new instance from DepartmentRepository

            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts(); // Middleware that make sure all requests secured in the deployment https
            }

            app.UseHttpsRedirection();
            // UseStaticFiles & UseRouting ==> the order effect in performance the UseStaticFiles write in the first (if we write UseRouting first need specific StaticFiles and go to take this files then it pass it again)
            app.UseStaticFiles();

            app.UseRouting();

            // the arrange of midleware is important this is wrong order how detect the access things without login first to detect the roles (user or admin or not have account)
            //app.UseAuthorization(); // Roles (to detect what can access)
            //app.UseAuthentication(); // Login


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}



/*
 Deparment Module : 
 ----> Model 
 ==> Name , Code , Description [Properties Department]
 ==> Id , CreatedBy , CreatedOn , ModifiedBy , ModifiedOn , IsDeleted (Soft Delete) [All Models] [Parent Class]
 
 
*/


/*
 => migration steps : build startup project ==> migration ==> Update-Database ----->[Run migration from presentation layer the output of migration in data access layer]
 => where we install the packages ?   - Tools  ==> Presentation Layer
                                      - EFCore ==> Data Access Layer (DbContext)
             

 We must detect the dataAccess layer when we add migrtion in package manager console to create the migration file inside it ==> Default project : Route.LC.DataAccess or by write attribute behind add-migration called -project Route.LC.DataAccess and we can detect -startupproject Route.LC.Presentation if we need to detect the folder we want to add migration file on it -outputdir Data/Migrations
 
 attribute called -verbose : to show all details 

*/