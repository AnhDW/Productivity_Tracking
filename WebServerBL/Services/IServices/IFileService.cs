namespace WebServerBL.Services.IServices
{
    public interface IFileService
    {
        string AddAttachment(IFormFile file);
        void DeleteAttachment(string url);
    }
}
