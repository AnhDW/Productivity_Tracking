using NAudio.Wave;

namespace WebServerBL.Services.IServices
{
    public interface ISoundService
    {
        void Start();
        void LightSignal(string color);
        void LineNumber(int number);
        void ClusterNumber(int number);

    }
}
