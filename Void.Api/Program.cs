using System.Reflection;
using System.Text.Json.Serialization;
using Void.Api.Extensions;
using Void.Application.Infrastructure.EntryPoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMemoryCache();

builder.Services.AddCollector(builder.Configuration);

builder.Services.AddBitMartExchange();
builder.Services.AddBitrueExchange();
builder.Services.AddBybitExchange();
builder.Services.AddCoinstoreExchange();
builder.Services.AddGateExchange();
builder.Services.AddHuobiExchange();
builder.Services.AddKrakenExchange();
builder.Services.AddKuCoinExchange();
builder.Services.AddMexcExchange();
builder.Services.AddOkxExchange();
builder.Services.AddXtComExchange();

builder.Services.AddAutoMapper(Assembly.GetAssembly(typeof(AutoMapperEntryPoint)));

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
