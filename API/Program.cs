
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Required for Swagger
builder.Services.AddSwaggerGen();           // Register Swagger

builder.Services.AddDbContext<StoreContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());    
var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
using var scope = app.Services.CreateScope(); 
var ServiceProvider = scope.ServiceProvider;    
var context = ServiceProvider.GetRequiredService<StoreContext>();
var logger = ServiceProvider.GetRequiredService<ILogger<Program>>();    
try
{
    await context.Database.MigrateAsync();
    await StoreContextSeed.SeedAsync(context, app.Services.GetRequiredService<ILoggerFactory>());
}
catch (Exception ex)
{
    logger.LogError(ex, "An error occurred during migration");
}
app.Run();
