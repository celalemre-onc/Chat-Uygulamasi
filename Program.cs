using Microsoft.EntityFrameworkCore;
using Proje_455.Data;
using Proje_455.Helpers;
using Proje_455.Hubs; // ? SignalR Hub'ýný tanýt
using System;

var builder = WebApplication.CreateBuilder(args);

// ? DbContext ayarý
builder.Services.AddDbContext<GuvenlikDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 41))));

// ? SignalR servisini ekle
builder.Services.AddSignalR();

// ? Session'ý aktif et
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ? MVC servisleri
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ? Hata yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// ? Varsayýlan route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ? SignalR ChatHub route’u
app.MapHub<ChatHub>("/chathub");

// ? RSA anahtarý ilk çalýþtýrmada oluþturulsun
if (!File.Exists("private.key") || !File.Exists("public.key"))
{
    KriptoHelper.RsaAnahtarOlustur();
}

app.Run();
