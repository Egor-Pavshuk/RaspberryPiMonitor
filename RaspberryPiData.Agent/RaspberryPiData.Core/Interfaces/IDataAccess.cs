using RaspberryPiData.Core.Models;

namespace RaspberryPiData.Core.Interfaces
{
    public interface IDataAccess
    {
        event Action<SensorData>? DataReceived;
        Task StartReadingAsync();
        void StopReading();
    }
}
