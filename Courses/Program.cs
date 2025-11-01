using Courses.Models.Options;
using Courses.Models.Services.Application;
using Courses.Models.Services.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionStringsConfig = builder.Configuration.GetSection("ConnectionStrings").Get<ConnectionStringsOptions>();
builder.Configuration.GetSection("Courses").Get<CoursesOptions>();

// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddTransient<ICourseService, AdoNetCourseService>();
builder.Services.AddTransient<ICourseService, EfCoreCourseService>();
builder.Services.AddTransient<IDatabaseAccessor, SqlServerDatabase>();
builder.Services.AddDbContextPool<OnlineCoursesDbContext>(optionsBuilder =>
{
    string connectionString = connectionStringsConfig.Default;

    optionsBuilder.UseSqlServer(connectionString);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

 

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
