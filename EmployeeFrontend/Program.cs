var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<EmployeeFrontend.Services.IExcelService, EmployeeFrontend.Services.ExcelService>();
builder.Services.AddScoped<EmployeeFrontend.Services.CabangService>();
builder.Services.AddScoped<EmployeeFrontend.Services.JabatanService>();
builder.Services.AddScoped<EmployeeFrontend.Services.PegawaiService>();
builder.Services.AddHttpClient("EmployeeApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5014/"); // Base URL of your backend API
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
