using Microsoft.EntityFrameworkCore;
using SalesApiDemo.Data;
using SalesApiDemo.Services;

var builder = WebApplication.CreateBuilder(args);

//DbContext with Sqlite
builder.Services.AddDbContext<SalesDbContext>(opt =>
    opt.UseSqlite("Data Source=sales.db"));

//Register DataLoader
builder.Services.AddScoped<IDataLoader, DataLoader>();








builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope  = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetService<SalesDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
