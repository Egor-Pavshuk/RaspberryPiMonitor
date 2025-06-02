using RaspberryPiData.Core.Models;
using RaspberryPiData.Core.OperationStatuses;

namespace RaspberryPiData.Core.Interfaces
{
    public interface IDataNotifier
    {
        Task<OperationStatus> NotifyTemperatureAsync(SensorData data);
    }
}
