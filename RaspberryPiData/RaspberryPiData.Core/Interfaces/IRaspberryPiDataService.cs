using RaspberryPiData.Core.Models;
using RaspberryPiData.Core.OperationStatuses;

namespace RaspberryPiData.Core.Interfaces
{
    public interface IRaspberryPiDataService
    {
        Task<OperationStatus> ProcessDataAsync(SensorData data);
    }
}
