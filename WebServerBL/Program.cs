using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text.Json.Serialization;
using WebServerBL.BackgroundServices;
using WebServerBL.Data;
using WebServerBL.Entities;
using WebServerBL.Extensions;
using WebServerBL.HubServices;
using WebServerBL.HubServices.IHubServices;
using WebServerBL.Services;
using WebServerBL.Services.IServices;
using WebServerBL.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
//        options.JsonSerializerOptions.WriteIndented = true; // Tùy chọn
//    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContextFactory<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Scoped);
//builder.Services.AddDbContext<AppDbContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("LocalConnection")));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<ILineService, LineService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ICacheService, CacheService>();
builder.Services.AddScoped<ISoundService, SoundService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IWorkerService, WorkerService>();
builder.Services.AddScoped<IDetailService, DetailService>();
builder.Services.AddScoped<IClusterService, ClusterService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IFactoryService, FactoryService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<IUserLineService, UserLineService>();
builder.Services.AddScoped<ILightBoxService, LightBoxService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOutputBoxService, OutputBoxService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<ITimeColumnService, TimeColumnService>();
builder.Services.AddScoped<IRemoteLineService, RemoteLineService>();
builder.Services.AddScoped<IEnterpriseService, EnterpriseService>();
builder.Services.AddScoped<ITrackOutputService, TrackOutputService>();
builder.Services.AddScoped<ILightSignalService, LightSignalService>();
builder.Services.AddScoped<IClusterDiagramService, ClusterDiagramService>();
builder.Services.AddScoped<IProductionPlanService, ProductionPlanService>();
builder.Services.AddScoped<IRecordLightSignalService, RecordLightSignalService>();
builder.Services.AddScoped<IColorOfProportionService, ColorOfProportionService>();
builder.Services.AddScoped<IButtonPressHistoryService, ButtonPressHistoryService>();
builder.Services.AddScoped<IClusterDiagramDetailService, ClusterDiagramDetailService>();
builder.Services.AddScoped<ILightsSignalsHistoryService, LightsSignalsHistoryService>();
builder.Services.AddScoped<IButtonPressHistoryDynamicTableService, ButtonPressHistoryDynamicTableService>();
//gRPC Service
builder.Services.AddGrpc();

builder.Services.AddScoped<INotificationHubService, NotificationHubService>();
builder.Services.AddSignalR();
builder.Services.AddHostedService<CacheCleanupService>();
//builder.Services.AddHostedService<UpdateProductPlanService>();
//builder.Services.AddHostedService<UpdateTheDateBeforePLService>();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("ApiSettings:JwtOptions"));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", builder =>
    {
        builder
            .WithOrigins("http://localhost:3000", "http://nangsuat.nbc-soctrang.vn:8283", "http://soctrang.nhabe.com.vn:8283",
            "http://nangsuat.bgg.vn:7777", "http://192.168.1.5:7777", "http://192.168.1.5:7001", "http://nangsuat.bgg.vn:7001"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", opt =>
    {
        opt.PermitLimit = 100; // tối đa 50 request
        opt.Window = TimeSpan.FromSeconds(1);
        opt.QueueLimit = 10;
    });
});

builder.AddAppAuthetication();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UsePathBase("/back-end");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/back-end/swagger/v1/swagger.json", "My API v1");
        options.RoutePrefix = string.Empty;
    });
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/back-end/swagger/v1/swagger.json", "My API v1");
        options.RoutePrefix = string.Empty;
    });
}
app.UseRateLimiter();

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers().RequireRateLimiting("api");
AddlyMigration();
app.MapHub<NotificationHub>("/hubs/notification");

//gRPC Service
app.MapGrpcService<WebServerBL.GrpcService.Services.OutputBoxService>();
//app.MapGet("/", () => "gRPC Server đang chạy!");

app.Run();

void AddlyMigration()
{
    using (var scope = app.Services.CreateScope())
    {
        var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (_db.Database.GetPendingMigrations().Count() > 0)
        {
            _db.Database.Migrate();
        }
    }
}
