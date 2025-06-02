using Iot.Device.DHTxx;
using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.Core.Models;
using UnitsNet;

namespace RaspberryPiData.IoT
{
    public class DataAccess : IDataAccess
    {
        private readonly int _pin = 4;
        private CancellationTokenSource? _cts;
        private Task? _readTask;
        public event Action<SensorData>? DataReceived;

        public DataAccess()
        {

        }

        public async Task StartReadingAsync()
        {
            if (_cts != null)
                return;

            Console.WriteLine($"Starting sensor on pin {_pin}");
            _cts = new CancellationTokenSource();
            _readTask = Task.Run(() => ReadLoopAsync(_cts.Token));
            await Task.CompletedTask;
        }

        public void StopReading()
        {
            _cts?.Cancel();
            _cts = null;
        }

        private async Task ReadLoopAsync(CancellationToken cancellationToken)
        {
            var sensorData = new SensorData()
            {
                DeviceId = "0",
                SensorType = "Dht11",
                TimeStamp = DateTime.Now,
            };
#if DEBUG
            sensorData.Data.Add("humidity", 0);
            sensorData.Data.Add("temperature", 0);

            while (!cancellationToken.IsCancellationRequested)
            {
                DataReceived?.Invoke(sensorData);
                await Task.Delay(2000, cancellationToken);
            }
#else
            using var dht11 = new Dht11(_pin);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    if (dht11.TryReadHumidity(out var humidity) && dht11.TryReadTemperature(out var temperature))
                    {
                        sensorData.Data.Add("humidity", humidity.Value);
                        sensorData.Data.Add("temperature", temperature.Value);

                        DataReceived?.Invoke(sensorData);
                    }
                    else
                    {
                        Console.WriteLine("Error reading DHT sensor");
                    }
                }
                catch (Exception)
                { }

                await Task.Delay(2000, cancellationToken);
            }
#endif
        }
    }
}
