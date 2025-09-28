using EfCoreDbsPerformance.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<PgDbContext>(
    opt =>
        opt.UseNpgsql("Server=localhost:5432; Username=postgres; Password=mysecretpassword; Database=localdb; Include Error Detail=true")
    );

builder.Services.AddDbContext<SqliteDbContext>(
    opt =>
        opt.UseSqlite("app.sqlite")
    );

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PgDbContext>();

    if (dbContext != null)
    {
        dbContext.Database.Migrate();
        dbContext.Database.ExecuteSqlRaw("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");
    }

    //var sqliteDbContext = scope.ServiceProvider.GetRequiredService<SqliteDbContext>();

    //if (sqliteDbContext != null)
    //{
    //    sqliteDbContext.Database.Migrate();
    //    //sqliteDbContext.Database.ExecuteSqlRaw("CREATE EXTENSION IF NOT EXISTS \"uuid-ossp\";");
    //}
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
