
using RaspberryPiData.Core.Models;

namespace RaspberryPiData.Core.Interfaces
{
    public interface IProcessDataService
    {
        void OnSensorDataReceived(SensorData data);
        Task StartReadingDataAsync();
        void StopReadingData();
    }
}
