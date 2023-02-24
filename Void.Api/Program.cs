using Refit;
using System.Reflection;
using System.Text.Json.Serialization;
using Void.Application.Brains;
using Void.Application.Exchanges.Abstractions;
using Void.Application.Exchanges.BitMart;
using Void.Application.Exchanges.Bitrue;
using Void.Application.Exchanges.Bybit;
using Void.Application.Exchanges.Coinstore;
using Void.Application.Exchanges.Gate;
using Void.Application.Exchanges.Hotbit;
using Void.Application.Exchanges.Huobi;
using Void.Application.Exchanges.Kraken;
using Void.Application.Exchanges.KuCoin;
using Void.Application.Exchanges.Mexc;
using Void.Application.Exchanges.Okx;
using Void.Application.Exchanges.XtCom;
using Void.Application.Infrastructure.EntryPoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMemoryCache();

builder.Services.AddHostedService<Collector>();
builder.Services.Configure<ExchangeManagerOptions>(builder.Configuration.GetSection(nameof(ExchangeManagerOptions)));

builder.Services.AddTransient<IExchangeClient, BitMartClient>();
builder.Services.AddTransient<IExchangeClient, BitrueClient>();
builder.Services.AddTransient<IExchangeClient, BybitClient>();
builder.Services.AddTransient<IExchangeClient, CoinstoreClient>();
builder.Services.AddTransient<IExchangeClient, GateClient>();
builder.Services.AddTransient<IExchangeClient, HotbitClient>();
builder.Services.AddTransient<IExchangeClient, HuobiClient>();
builder.Services.AddTransient<IExchangeClient, KrakenClient>();
builder.Services.AddTransient<IExchangeClient, KuCoinClient>();
builder.Services.AddTransient<IExchangeClient, MexcClient>();
builder.Services.AddTransient<IExchangeClient, OkxClient>();
builder.Services.AddTransient<IExchangeClient, XtComClient>();

builder.Services.AddRefitClient<IBitMartExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api-cloud.bitmart.com/spot/v1"));
builder.Services.AddRefitClient<IBitrueExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://openapi.bitrue.com/api/v1"));
builder.Services.AddRefitClient<IBybitExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.bybit.com/spot/v3"));
builder.Services.AddRefitClient<ICoinstoreExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.coinstore.com/api/v1"));
builder.Services.AddRefitClient<IGateExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.gateio.ws/api/v4"));
builder.Services.AddRefitClient<IHotbitExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.hotbit.io/api/v1"));
builder.Services.AddRefitClient<IHuobiExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.huobi.pro"));
builder.Services.AddRefitClient<IKuCoinExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.kucoin.com/api"));
builder.Services.AddRefitClient<IMexcExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.mexc.com/api/v3"));
builder.Services.AddRefitClient<IOkxExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://www.okx.com/api/v5"));
builder.Services.AddRefitClient<IXtComExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://sapi.xt.com/v4"));

builder.Services.AddHttpClient<IKrakenExchange, KrakenExchange>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.kraken.com"));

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
