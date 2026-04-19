using WebApplicationBL.Client.Services.IServices;
using WebApplicationBL.Client.Services;
using WebApplicationBL.Client.Utility;
using WebApplicationBL.Client.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<ILineService, LineService>();
builder.Services.AddHttpClient<IClusterService, ClusterService>();
builder.Services.AddHttpClient<IDetailService, DetailService>();
builder.Services.AddHttpClient<IClusterDiagramService, ClusterDiagramService>();
builder.Services.AddHttpClient<IClusterDiagramDetailService, ClusterDiagramDetailService>();
builder.Services.AddHttpClient<IOutputBoxService, OutputBoxService>();

SD.UrlAPIBase = builder.Configuration["ServiceUrls:UrlAPIBase"]!;

builder.Services.AddScoped<ITokenProvider, TokenProvider>();
builder.Services.AddScoped<IBaseService, BaseService>();
builder.Services.AddScoped<ILineService, LineService>();
builder.Services.AddScoped<IClusterService, ClusterService>();
builder.Services.AddScoped<IDetailService, DetailService>();
builder.Services.AddScoped<IClusterDiagramService, ClusterDiagramService>();
builder.Services.AddScoped<IClusterDiagramDetailService, ClusterDiagramDetailService>();
builder.Services.AddScoped<IOutputBoxService, OutputBoxService>();

builder.Services.AddScoped<SetLayoutViewBagFilter>();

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
