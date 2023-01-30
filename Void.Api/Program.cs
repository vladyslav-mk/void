using Refit;
using Void.Application.Brains;
using Void.Application.Exchanges.Bybit;
using Void.Application.Exchanges.Gate;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHostedService<TickerCollector>();

builder.Services.AddRefitClient<IGateExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.gateio.ws/api/v4"));
builder.Services.AddRefitClient<IBybitExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.bybit.com/spot/v3"));

builder.Services.AddControllers();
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
