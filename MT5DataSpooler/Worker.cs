using MT5SymbolFetcher.MT5;
using MT5SymbolFetcher.MT5.Models;
using Microsoft.Extensions.Options;

namespace MT5SymbolFetcher
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly MT5Manager _mt5Manager;
        private readonly int _fetchIntervalMinutes;

        public Worker(
            ILogger<Worker> logger,
            MT5Manager mt5Manager,
            IConfiguration configuration)
        {
            _logger = logger;
            _mt5Manager = mt5Manager;
            _fetchIntervalMinutes = configuration.GetValue<int>("FetchInterval:Minutes", 1);
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("MT5 Symbol Fetcher Worker starting at: {time}", DateTimeOffset.Now);

            // Connect to MT5 on startup
            var connected = _mt5Manager.Connect();

            if (!connected)
            {
                _logger.LogCritical("Failed to connect to MT5 server. Worker will not start.");
                throw new Exception("MT5 connection failed");
            }

            await base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("MT5 Symbol Fetcher Worker is running. Fetch interval: {Minutes} minute(s)",
                _fetchIntervalMinutes);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await FetchAndLogSymbols();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while fetching symbols");
                }

                // Wait for the specified interval
                await Task.Delay(TimeSpan.FromMinutes(_fetchIntervalMinutes), stoppingToken);
            }
        }

        private Task FetchAndLogSymbols()
        {
            _logger.LogInformation("========================================");
            _logger.LogInformation("Fetching symbols at: {Time}", DateTimeOffset.Now);
            _logger.LogInformation("========================================");

            if (!_mt5Manager.IsConnected)
            {
                _logger.LogWarning("Not connected to MT5. Attempting to reconnect...");
                var reconnected = _mt5Manager.Connect();

                if (!reconnected)
                {
                    _logger.LogError("Reconnection failed. Skipping this fetch cycle.");
                    return Task.CompletedTask;
                }
            }

            var symbols = _mt5Manager.GetAllSymbols();

            if (symbols.Count == 0)
            {
                _logger.LogWarning("No symbols retrieved from MT5 server");
                return Task.CompletedTask;
            }

            _logger.LogInformation("Retrieved {Count} symbols:", symbols.Count);
            _logger.LogInformation("");

            foreach (var symbol in symbols)
            {
                _logger.LogInformation(
                    "Symbol: {Symbol,-12} | Bid: {Bid,10:F5} | Ask: {Ask,10:F5} | Digits: {Digits} | Description: {Description}",
                    symbol.Symbol,
                    symbol.Bid,
                    symbol.Ask,
                    symbol.Digits,
                    symbol.Description);
            }

            _logger.LogInformation("");
            _logger.LogInformation("========================================");
            _logger.LogInformation("Fetch completed. Next fetch in {Minutes} minute(s)", _fetchIntervalMinutes);
            _logger.LogInformation("========================================");
            _logger.LogInformation("");

            return Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("MT5 Symbol Fetcher Worker is stopping...");

            _mt5Manager.Disconnect();

            await base.StopAsync(cancellationToken);

            _logger.LogInformation("MT5 Symbol Fetcher Worker stopped");
        }
    }
}