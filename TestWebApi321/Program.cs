using Microsoft.EntityFrameworkCore;
using TestWebApi321.DatabaseContext;
using TestWebApi321.Interfaces;
using TestWebApi321.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ContextDb>(p => p.UseNpgsql(builder.Configuration.GetConnectionString("TestDbString")), ServiceLifetime.Scoped);
builder.Services.AddScoped<IUsersLoginsService, UserLoginService>();
builder.Services.AddScoped<ICoinService, CoinService>();
builder.Services.AddScoped<CoinService>();
builder.Services.AddScoped<ISkinShopService, SkinShopService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUnity", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowUnity");

app.UseAuthorization();

app.MapControllers();

app.Run();
