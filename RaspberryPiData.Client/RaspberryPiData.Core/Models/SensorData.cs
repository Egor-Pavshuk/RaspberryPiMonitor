
namespace RaspberryPiData.Core.Models
{
    public class SensorData
    {
        public string DeviceId { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public DateTime TimeStamp { get; set; }
        public Dictionary<string, double> Data { get; set; } = [];
    }
}
