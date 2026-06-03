using GymManagementSystemMVC02.DAL.Repositories.Classes;
using GymManagementSystemMVC02.DAL.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


//#region Services
////builder.Services.AddScoped<IPlanRepository , MockRepository>();
//builder.Services.AddScoped<IPlanRepository, PlanRepository>();
//#endregion


#region Service
//builder.Services.AddScoped<IPlanRepository , MockRepository>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
#endregion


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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
