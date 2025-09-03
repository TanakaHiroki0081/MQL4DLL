using System;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json;

namespace Mt4Bridge
{
    public static class Entry
    {
        // Exported function MT4 can call.
        // NOTE: MT4 strings are Unicode (UTF-16), so use LPWStr and StdCall.
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate int SendTradeDelegate(
            int ticket,
            [MarshalAs(UnmanagedType.LPWStr)] string symbol,
            double volume,
            double sl,
            double tp,
            int type,
            int magic,
            [MarshalAs(UnmanagedType.LPWStr)] string comment,
            [MarshalAs(UnmanagedType.LPWStr)] string action,
            [MarshalAs(UnmanagedType.LPWStr)] string url);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        public delegate int SendTradeJsonDelegate(
            [MarshalAs(UnmanagedType.LPWStr)] string json,
            [MarshalAs(UnmanagedType.LPWStr)] string url);

        // Export the functions using standard Windows DLL export mechanism
        public static int SendTrade(
            int ticket,
            [MarshalAs(UnmanagedType.LPWStr)] string symbol,
            double volume,
            double sl,
            double tp,
            int type,
            int magic,
            [MarshalAs(UnmanagedType.LPWStr)] string comment,
            [MarshalAs(UnmanagedType.LPWStr)] string action,
            [MarshalAs(UnmanagedType.LPWStr)] string url // e.g. "http://127.0.0.1:8000/mt4/trade"
        )
        {
            try
            {
                // Ensure TLS works if you switch to https
                ServicePointManager.Expect100Continue = false;
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                var payload = new
                {
                    ticket = ticket,
                    symbol = symbol,
                    volume = volume,
                    sl = sl,
                    tp = tp,
                    type = type,
                    magic = magic,
                    comment = comment,
                    action = action
                };

                var json = JsonConvert.SerializeObject(payload);
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var resp = client.PostAsync(url, content).GetAwaiter().GetResult();
                    return resp.IsSuccessStatusCode ? 1 : 0; // 1=OK, 0=HTTP error
                }
            }
            catch
            {
                return -1; // exception
            }
        }

        // Optional: export taking raw JSON (handy if you build JSON in MQL4)
        public static int SendTradeJson(
            [MarshalAs(UnmanagedType.LPWStr)] string json,
            [MarshalAs(UnmanagedType.LPWStr)] string url)
        {
            try
            {
                ServicePointManager.Expect100Continue = false;
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var resp = client.PostAsync(url, content).GetAwaiter().GetResult();
                    return resp.IsSuccessStatusCode ? 1 : 0;
                }
            }
            catch
            {
                return -1;
            }
        }
    }
}
