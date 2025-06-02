using RaspberryPiData.Core.Enums;

namespace RaspberryPiData.Core.OperationStatuses
{
    public class OperationStatus
    {
        public OperationResultStatus Status { get; set; }
        public string? Message { get; set; }
    }
}
