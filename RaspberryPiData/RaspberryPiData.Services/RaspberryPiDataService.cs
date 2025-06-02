using RaspberryPiData.Core.Enums;
using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.Core.Models;
using RaspberryPiData.Core.OperationStatuses;

namespace RaspberryPiData.Services
{
    public class RaspberryPiDataService : IRaspberryPiDataService
    {
        private readonly IDataNotifier _notifier;

        public RaspberryPiDataService(IDataNotifier notifier)
        {
            _notifier = notifier;
        }

        public async Task<OperationStatus> ProcessDataAsync(SensorData data)
        {
            var result = new OperationStatus()
            {
                Status = OperationResultStatus.Failed,
            };

            try
            {
                result = await _notifier.NotifyTemperatureAsync(data);
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }

            return result;
        }
    }
}
