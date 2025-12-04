using MT5SymbolFetcher;
using MT5SymbolFetcher.MT5;
using MT5SymbolFetcher.MT5.Models;

var builder = Host.CreateApplicationBuilder(args);

// Configure MT5 connection from appsettings.json
var mt5Config = new MT5ConnectionConfig();
builder.Configuration.GetSection("MT5Connection").Bind(mt5Config);

// Register MT5Manager as a singleton
builder.Services.AddSingleton(mt5Config);
builder.Services.AddSingleton<MT5Manager>();

// Register the Worker service
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();