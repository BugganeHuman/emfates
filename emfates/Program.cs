using emfates.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore;
using emfates;
using Microsoft.AspNetCore.HttpOverrides;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

string connectingString = builder.Environment.IsProduction()
    ? "Data Source=/home/ubuntu/dbs/emfates.db"
    : "Data Source=emfates.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectingString));

builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(option =>
{
    option.LoginPath = "/Users/Login";
});

builder.Services.AddControllersWithViews();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// ===================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<User>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }
    
    string? password = DotNetEnv.Env.GetString("AdminPassword");

    if (string.IsNullOrWhiteSpace(password))
        throw new Exception("Admin password is missing!");

    var admin = await userManager.FindByNameAsync("admin");

    if (admin is null)
    {
        admin = new User
        {
            UserName = "admin"
        };

        var result = await userManager.CreateAsync(admin, password);
    }

    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        await userManager.AddToRoleAsync(admin, "Admin");
    }

}

// ===================================================
app.Run();
