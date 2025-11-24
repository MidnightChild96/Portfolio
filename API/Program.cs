using StackExchange.Profiling;
using Asp.Versioning;
using PopsicleFactoryAPI.Application.Services;
using PopsicleFactoryAPI.Application.Factories;
using PopsicleFactoryAPI.Domain.Repository;
using PopsicleFactoryAPI.Persistence.EF;
using PopsicleFactoryAPI.API.Constants;
using PopsicleFactoryAPI.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

var defaultAPIVersion = new ApiVersion(ApiConstants.ApiVersioning.DefaultMajor, ApiConstants.ApiVersioning.DefaultMinor);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddPolicy(ApiConstants.Cors.AllowEverythingPolicy, p => p
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddDbContext<PopsicleFactoryAPIDbContext>();

builder.Services.AddMiniProfiler(options =>
{
    options.RouteBasePath = ApiConstants.Profiler.RouteBasePath;
}).AddEntityFramework();

builder.Services.AddScoped<IPopsicleRepository, PopsicleRepository>();
builder.Services.AddScoped<IPopsicleFactory, PopsicleFactory>();
builder.Services.AddScoped<IPopsicleAppService, PopsicleAppService>();

builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<IBrandFactory, BrandFactory>();
builder.Services.AddScoped<IBrandAppService, BrandAppService>();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = defaultAPIVersion;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PopsicleFactoryAPIDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiniProfiler();
app.UseHttpsRedirection();
app.UseCors(ApiConstants.Cors.AllowEverythingPolicy);
app.MapControllers();
app.Run();