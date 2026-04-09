using Books.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Books
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //These are what to copy over!!
            var connString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<BooksDbContext>(options => options.UseSqlServer(connString));

            builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<BooksDbContext>().AddDefaultTokenProviders();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = $"/Identity/Account/Login";
                options.LogoutPath = $"/Identity/Account/Logout";
                options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
            });
            builder.Services.AddRazorPages();
            builder.Services.AddScoped<IEmailSender, EmailSender>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{Area=Customer}/{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}

/* For the Midterm:
 *      MVC Application - Make sure not to add anything unneeded, like the identity, logiins, areas, etc. 
 *      2 Models (That will be related like (Course and Instructor))
 *      A Controller (That will have (2) functionalities like (Index - List of things/Course, Update/Add Course)
 *      2 Views (Like the Create, Edit, Details, Delete, etc.)
 *      
 *      Create New Project
 *      ASP.NET Core Web App (MVC)
 *      Name it whatever
 *      Authentication: None (No User Accounts)
 *      .NET 10 and leave the rest the same
 *      
 *      First thing to tweak
 *      1. go to appsettings.json
 *      2. copy the connection string from this project over to the midterm project under the Allowed Host within the last "}" bracket
 *      
 *      Second thing to tweak
 *      1. go to program.cs
 *      2.copy the connection string (var connection = builder.Configuration....), builder.servcises string (builder.Services.AddDbContext....) from this project over to the midterm project.
 *      3. This will cause an error so I will then need to make sure to create the DbContext class in the data folder and name it accordingly. 
 *      4. Within the DbContext class make sure to look at this projects DbContext to configure it correclty. Make sure to have the dependency injection 
 *      
 *      Third thing to tweak - Might also have given a pre-done project with this info done.
 *      1. Right click project name > click "Manage NuGet Packages" > go to "Browse.
 *      2. Add these Packages: (recommend using all on the same version (10.0.2 or 3) all must be same).
 *              a. Microsoft.EntityFrameworkCore
 *              b. Microsoft.EntityFrameworkCore.Sqlite
 *              c. Microsoft.EntityFrameworkCore.SqlServer
 *              d. Microsoft.EntityFrameworkCore.Tools
 *              
 *      Fourth thing to do
 *      1. Go to models folder and create models.
 *      2. Work on controller side of things and work on the controller.
 *      
 *      Important Notes
 *      1. Bring in only things we will need
 *          a. Will not need the code to upload files.
 *          b. Will need if working on 2 models need someway to bring data in from another model.
 *              i. Like when creating a new book record, will need to also look at the existing category and for that in this project we used the dropdown menu.
 *              ii. This was built using ViewBag, ViewData, or ViewModel.
 *              iii. Another example may be creating a course and viewing instructors or vice versa.
 *      
 *      When sending this project to Nazir
 *          1. Right click project name
 *          2. Open file explorer - make sure project is saved and closed.
 *          3. Go 1 level up, to the folder that holds the bunch of folders for the project.
 *          4. Right click project folder and then compress to ZipFile
 *          5. Then upload it to Google Drive and share it with him (sanazir@mix.wvu.edu)
 */