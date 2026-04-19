namespace WebApplicationBL.Client.Services.IServices
{
    public interface ITokenProvider
    {
        void SetToken(string token);
        string? GetToken();
        void ClearToken();
        void SetCookies(string key, object obj);
        object? GetCookies(string key);
        void ClearAllCookies();
    }
}
