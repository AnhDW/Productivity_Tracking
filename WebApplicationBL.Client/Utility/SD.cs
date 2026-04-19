namespace WebApplicationBL.Client.Utility
{
    public class SD
    {
        public static string UrlAPIBase { get; set; }
        public const string TokenCookie = "_token";
        public enum ApiType
        {
            GET,
            POST,
            PUT,
            DELETE
        }

        public enum ContentType
        {
            Json,
            MultipartFormData,
        }
    }
}
