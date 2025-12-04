using MT5SymbolFetcher.MT5.Models;
using Microsoft.Extensions.Logging;

namespace MT5SymbolFetcher.MT5
{
    /// <summary>
    /// MT5 Manager API wrapper with connection and symbol management
    /// </summary>
    public class MT5Manager : IDisposable
    {
        private readonly ILogger<MT5Manager> _logger;
        private readonly MT5ConnectionConfig _config;
        private IntPtr _managerHandle = IntPtr.Zero;
        private bool _disposed = false;

        public bool IsConnected => _managerHandle != IntPtr.Zero &&
                                   MT5Interop.MTManagerIsConnected(_managerHandle);

        public MT5Manager(ILogger<MT5Manager> logger, MT5ConnectionConfig config)
        {
            _logger = logger;
            _config = config;
        }

        /// <summary>
        /// Initialize and connect to MT5 server
        /// </summary>
        public bool Connect()
        {
            try
            {
                if (_managerHandle != IntPtr.Zero)
                {
                    _logger.LogWarning("Manager already initialized. Disconnecting first.");
                    Disconnect();
                }

                _logger.LogInformation("Creating MT5 Manager API interface...");
                _managerHandle = MT5Interop.MTManagerCreate(MT5Interop.MT_MANAGER_API_VERSION);

                if (_managerHandle == IntPtr.Zero)
                {
                    _logger.LogError("Failed to create MT5 Manager API interface");
                    return false;
                }

                _logger.LogInformation("Connecting to MT5 Server: {Server}:{Port}", _config.Server, _config.Port);

                var serverAddress = $"{_config.Server}:{_config.Port}";
                var result = MT5Interop.MTManagerConnect(
                    _managerHandle,
                    serverAddress,
                    ulong.Parse(_config.Login),
                    _config.Password,
                    null, // No proxy
                    null, // No proxy address
                    _config.Timeout);

                if (result != MT5RetCode.MT_RET_OK)
                {
                    _logger.LogError("Failed to connect to MT5 server. Error code: {ErrorCode}", result);
                    MT5Interop.MTManagerRelease(_managerHandle);
                    _managerHandle = IntPtr.Zero;
                    return false;
                }

                _logger.LogInformation("Successfully connected to MT5 server");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during MT5 connection");
                return false;
            }
        }

        /// <summary>
        /// Disconnect from MT5 server
        /// </summary>
        public void Disconnect()
        {
            if (_managerHandle == IntPtr.Zero)
                return;

            try
            {
                _logger.LogInformation("Disconnecting from MT5 server...");
                MT5Interop.MTManagerDisconnect(_managerHandle);
                MT5Interop.MTManagerRelease(_managerHandle);
                _managerHandle = IntPtr.Zero;
                _logger.LogInformation("Disconnected successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during disconnect");
            }
        }

        /// <summary>
        /// Get all symbols from MT5 server
        /// </summary>
        public List<MT5Symbol> GetAllSymbols()
        {
            var symbols = new List<MT5Symbol>();

            if (!IsConnected)
            {
                _logger.LogWarning("Not connected to MT5 server");
                return symbols;
            }

            try
            {
                // Get total number of symbols
                var result = MT5Interop.MTManagerSymbolTotal(_managerHandle, out uint total);

                if (result != MT5RetCode.MT_RET_OK)
                {
                    _logger.LogError("Failed to get symbol count. Error code: {ErrorCode}", result);
                    return symbols;
                }

                _logger.LogInformation("Total symbols available: {Total}", total);

                // Fetch each symbol
                for (uint i = 0; i < total; i++)
                {
                    result = MT5Interop.MTManagerSymbolNext(_managerHandle, i, out MT5Symbol symbol);

                    if (result == MT5RetCode.MT_RET_OK)
                    {
                        symbols.Add(symbol);
                    }
                    else if (result != MT5RetCode.MT_RET_OK_NONE)
                    {
                        _logger.LogWarning("Failed to get symbol at index {Index}. Error: {ErrorCode}", i, result);
                    }
                }

                _logger.LogInformation("Successfully fetched {Count} symbols", symbols.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while fetching symbols");
            }

            return symbols;
        }

        /// <summary>
        /// Get specific symbol by name
        /// </summary>
        public MT5Symbol? GetSymbol(string symbolName)
        {
            if (!IsConnected)
            {
                _logger.LogWarning("Not connected to MT5 server");
                return null;
            }

            try
            {
                var result = MT5Interop.MTManagerSymbolGet(_managerHandle, symbolName, out MT5Symbol symbol);

                if (result == MT5RetCode.MT_RET_OK)
                {
                    return symbol;
                }

                _logger.LogWarning("Symbol {Symbol} not found. Error: {ErrorCode}", symbolName, result);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while fetching symbol {Symbol}", symbolName);
                return null;
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            Disconnect();
            _disposed = true;
            GC.SuppressFinalize(this);
        }

        ~MT5Manager()
        {
            Dispose();
        }
    }
}