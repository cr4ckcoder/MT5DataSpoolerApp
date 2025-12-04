using System.Runtime.InteropServices;

namespace MT5SymbolFetcher.MT5.Models
{
    /// <summary>
    /// MT5 API return codes
    /// </summary>
    public enum MT5RetCode
    {
        MT_RET_OK = 0,
        MT_RET_OK_NONE = 1,
        MT_RET_ERROR = 2,
        MT_RET_ERR_PARAMS = 3,
        MT_RET_ERR_DATA = 4,
        MT_RET_ERR_DISK = 5,
        MT_RET_ERR_MEM = 6,
        MT_RET_ERR_NETWORK = 7,
        MT_RET_ERR_PERMISSIONS = 8,
        MT_RET_ERR_TIMEOUT = 9,
        MT_RET_ERR_CONNECTION = 10,
        MT_RET_ERR_NOCONNECT = 11,
        MT_RET_ERR_AUTH = 12,
        MT_RET_ERR_NOTFOUND = 13
    }

    /// <summary>
    /// Symbol information structure
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Unicode)]
    public struct MT5Symbol
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string Symbol;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string Description;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string Path;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
        public string CurrencyBase;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
        public string CurrencyProfit;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
        public string CurrencyMargin;

        public int Digits;
        public int TradeMode;
        public double Bid;
        public double Ask;
        public double Last;
        public long Time;
    }

    /// <summary>
    /// Connection configuration
    /// </summary>
    public class MT5ConnectionConfig
    {
        public string Server { get; set; } = string.Empty;
        public int Port { get; set; } = 443;
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Timeout { get; set; } = 30000; // 30 seconds
    }
}