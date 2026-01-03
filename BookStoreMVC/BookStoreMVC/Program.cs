var builder = WebApplication.CreateBuilder(args);

// --- 1. THÊM CÁC D?CH V? (SERVICES) ---

// Thêm d?ch v? MVC
builder.Services.AddControllersWithViews();

// Thêm d?ch v? Razor Pages (n?u c?n dùng song song)
builder.Services.AddRazorPages();

// QUAN TR?NG: Ðang ký HttpContextAccessor 
// (Ð? dùng du?c @inject IHttpContextAccessor trong View Index.cshtml)
builder.Services.AddHttpContextAccessor();

// QUAN TR?NG: Thêm d?ch v? Session d? luu dang nh?p
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Phiên dang nh?p t?n t?i 30 phút
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// --- 2. C?U HÌNH PIPELINE (MIDDLEWARE) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Cho phép dùng file tinh (CSS, JS, ?nh trong wwwroot)
app.UseStaticFiles();

app.UseRouting();

// QUAN TR?NG: Kích ho?t Session (Ph?i d?t tru?c UseAuthorization)
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

// Ð?nh tuy?n cho MVC Controller (Uu tiên ch?y cái này)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Ð?nh tuy?n cho Razor Pages (n?u có)
app.MapRazorPages();

app.Run();