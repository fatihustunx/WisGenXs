using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen.Operasyonlar.Ozellikler.xEkOzellikler
{
    public class xEkFonksiyonlar
    {
        public static string logUsing = "using App.Appxs.Apps.Logging;";
        public static string cacheUsing = "using App.Appxs.Apps.Caching;";
        public static string authsUsing = "using App.Appxs.eSecurities;";

        public static string logReq = "ILoggingRequest";
        public static string cacheReq = "ICachingRequest";
        public static string cacherReq = "ICacheRemoverRequest";
        public static string authsReq = "IAuthsRequest";

        public static string authsParams = "public string[] Roles => new[] { \"Admin\" };";
        public static string cacheParams = "public string? CacheGroupKey => \"AppEntityFeatures\";\r\n" +
            "    public string CacheKey => \"AppEntityFeature3\";\r\n    public bool BypassCache { get; }";
        public static string cacherParams = "public string CacheGroupKey => \"AppEntityFeatures\";\r\n    public bool BypassCache { get; }";
    }
}