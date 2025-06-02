using Microsoft.AspNetCore.SignalR.Client;
using RaspberryPiData.Core.Models;

namespace RaspberryPiData.Infrastructure.SignalR
{
    public class DataHubClient
    {
        private const string _connectionString = "https://localhost:7246/hub/data";
        private readonly HubConnection _hubConnection;
        public event Action<SensorData>? TemperatureReceived;

        public DataHubClient()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl(_connectionString)
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<SensorData>("TemperatureReceived", data =>
            {
                TemperatureReceived?.Invoke(data);
            });
        }

        public async Task StartAsync() => await _hubConnection.StartAsync();
        public async Task StopAsync() => await _hubConnection.StopAsync();
    }
}
