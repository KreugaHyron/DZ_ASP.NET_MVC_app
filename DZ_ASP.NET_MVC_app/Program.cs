var builder = WebApplication.CreateBuilder(args);

// Додавання сервісів для контролерів та представлень
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Конфігурація HTTP-запитів
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Task}/{action=Index}/{id?}"); // Змінено маршрут за замовчуванням на Task

app.Run();