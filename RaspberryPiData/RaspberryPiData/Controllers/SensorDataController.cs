using Microsoft.AspNetCore.Mvc;
using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.Core.Models;

namespace RaspberryPiData.Controllers
{
    [ApiController]
    [Route("api/data")]
    public class SensorDataController : ControllerBase
    {
        private readonly IRaspberryPiDataService _services;

        private readonly ILogger<SensorDataController> _logger;

        public SensorDataController(ILogger<SensorDataController> logger, IRaspberryPiDataService services)
        {
            _logger = logger;
            _services = services;
        }

        [HttpPost("sensordata")]
        public async Task<IActionResult> SendSensorData([FromBody] SensorData data)
        {
            IActionResult result;

            try
            {
                var operationResult = await _services.ProcessDataAsync(data);
                if (operationResult.Status == Core.Enums.OperationResultStatus.Success)
                {
                    result = Ok();
                }
                else
                {
                    result = BadRequest(operationResult.Message);
                }
            }
            catch (Exception e)
            {
                result = BadRequest(e.Message);
            }

            return result;
        }
    }
}
