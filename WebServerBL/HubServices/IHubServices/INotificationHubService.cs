namespace WebServerBL.HubServices.IHubServices
{
    public interface INotificationHubService
    {
        Task SendNotification(string message);
        Task GetAllLight();
    }
}
