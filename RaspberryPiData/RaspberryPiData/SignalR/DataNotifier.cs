using Microsoft.AspNetCore.SignalR;
using RaspberryPiData.Core.Enums;
using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.Core.Models;
using RaspberryPiData.Core.OperationStatuses;

namespace RaspberryPiData.SignalR
{
    public class DataNotifier : IDataNotifier
    {
        private readonly IHubContext<DataHub> _hubContext;
        public DataNotifier(IHubContext<DataHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task<OperationStatus> NotifyTemperatureAsync(SensorData data)
        {
            var result = new OperationStatus()
            {
                Status = OperationResultStatus.Failed,
            };

            try
            {
                await _hubContext.Clients.All.SendAsync("TemperatureReceived", data);
                result.Status = OperationResultStatus.Success;
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }

            return result;
        }
    }
}
