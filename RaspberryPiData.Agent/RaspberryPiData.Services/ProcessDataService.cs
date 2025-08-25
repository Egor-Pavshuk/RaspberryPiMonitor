using Microsoft.Extensions.DependencyInjection;
using RaspberryPiData.Core.Constants;
using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.Core.Models;
using RaspberryPiData.DependencyInjection;
using System.Text;
using System.Text.Json;

namespace RaspberryPiData.Services
{
    public class ProcessDataService : IProcessDataService
    {
        private readonly IDataAccess _dataAccess;

        public ProcessDataService()
        {
            _dataAccess = DependencyInjection.DependencyInjection.ServiceProvider.GetRequiredService<IDataAccess>();
            
        }

        public async Task StartReadingDataAsync()
        {
            _dataAccess.DataReceived += OnSensorDataReceived;
            await _dataAccess.StartReadingAsync();
        } 

        public void StopReadingData()
        {
            _dataAccess.DataReceived -= OnSensorDataReceived;
            _dataAccess.StopReading();
        } 

        public async void OnSensorDataReceived(SensorData data)
        {
            try
            {
                var uri = string.Format("{0}{1}/{2}",
                    Configurations.GetConfiguration(Constants.ApiScheme),
                    Configurations.GetConfiguration(Constants.ApiHost),
                    Configurations.GetConfiguration(Constants.ApiTemperaturePath));

                using StringContent jsonContent = new(
                    JsonSerializer.Serialize(data),
                    Encoding.UTF8,
                    "application/json");

                using HttpClient client = new();

                var response = await client.PostAsync(uri, jsonContent); //todo implement logs

#if DEBUG
                Console.WriteLine(response.StatusCode);
#endif
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                _dataAccess.StopReading();
                await _dataAccess.StartReadingAsync();
            }
        }
    }
}
