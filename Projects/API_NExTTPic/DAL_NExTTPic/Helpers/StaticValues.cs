/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Nishanthi D                         07-Feb-2025                       Initial
------------------------------------------------------------------------------------------------------------------------------------------------------*/

namespace DAL_NExTTPic.Helpers
{
    public static class StaticValues
    {
        public static IDictionary<string, string> tokenList = new Dictionary<string, string>();
        public static IDictionary<string, string> browserPublicKey = new Dictionary<string, string>();
        public static IDictionary<string, string> apiPrivateKey = new Dictionary<string, string>();
        public static readonly object TokenLock = new object();
        public static readonly Dictionary<string, (DateTime, string)> TokenCache = new Dictionary<string, (DateTime, string)>();
        public static readonly object AppLogFileLock = new object();
        public static readonly object APILogFileLock = new object();
    }

    public static class BusinessConstants
    {
        public const string applicationName = "API_NExTTPic";
        public static string ErrorFolderName;
    }
}
