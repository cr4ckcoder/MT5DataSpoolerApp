using System.Runtime.InteropServices;
using MT5SymbolFetcher.MT5.Models;

namespace MT5SymbolFetcher.MT5
{
    /// <summary>
    /// P/Invoke declarations for MT5 Manager API
    /// </summary>
    internal static class MT5Interop
    {
        private const string DllName = "MetaQuotes.MT5ManagerAPI64.dll";

        /// <summary>
        /// Create Manager API interface
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr MTManagerCreate(uint version);

        /// <summary>
        /// Release Manager API interface
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        public static extern void MTManagerRelease(IntPtr manager);

        /// <summary>
        /// Connect to MT5 server
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern MT5RetCode MTManagerConnect(
            IntPtr manager,
            [MarshalAs(UnmanagedType.LPWStr)] string server,
            ulong login,
            [MarshalAs(UnmanagedType.LPWStr)] string password,
            [MarshalAs(UnmanagedType.LPWStr)] string? proxyType,
            [MarshalAs(UnmanagedType.LPWStr)] string? proxyAddress,
            int timeout);

        /// <summary>
        /// Disconnect from MT5 server
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        public static extern MT5RetCode MTManagerDisconnect(IntPtr manager);

        /// <summary>
        /// Check if connected
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool MTManagerIsConnected(IntPtr manager);

        /// <summary>
        /// Get total number of symbols
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        public static extern MT5RetCode MTManagerSymbolTotal(IntPtr manager, out uint total);

        /// <summary>
        /// Get symbol by index
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        public static extern MT5RetCode MTManagerSymbolNext(
            IntPtr manager,
            uint index,
            out MT5Symbol symbol);

        /// <summary>
        /// Get symbol by name
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern MT5RetCode MTManagerSymbolGet(
            IntPtr manager,
            [MarshalAs(UnmanagedType.LPWStr)] string symbolName,
            out MT5Symbol symbol);

        /// <summary>
        /// API version constant
        /// </summary>
        public const uint MT_MANAGER_API_VERSION = 3200; // Adjust based on your SDK version
    }
}