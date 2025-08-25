using Iot.Device.DHTxx;
using Iot.Device.OneWire;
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
                SensorType = "DS18B20",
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
            string basePath = "/sys/bus/w1/devices/";
            string deviceFolder = Directory.GetDirectories(basePath, "28-*")[0];
            string tempFile = Path.Combine(deviceFolder, "w1_slave");

            #region DS18B20

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    string[] lines = File.ReadAllLines(tempFile);
                    if (lines[0].Contains("YES"))
                    {
                        int tempIndex = lines[1].IndexOf("t=");
                        if (tempIndex != -1)
                        {
                            string tempStr = lines[1].Substring(tempIndex + 2);
                            if (double.TryParse(tempStr, out double tempMilli))
                            {
                                double tempCelsius = tempMilli / 1000.0;

                                if (sensorData.Data.ContainsKey("temperature"))
                                {
                                    sensorData.Data["temperature"] = tempCelsius;
                                }
                                else
                                {
                                    sensorData.Data.Add("temperature", tempCelsius);
                                }
                                DataReceived?.Invoke(sensorData);

                                //Console.WriteLine("Temperature: {0}", tempCelsius);
                            }
                            else
                            {
                                Console.WriteLine("Error reading DS18B20 sensor");
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

                await Task.Delay(2000, cancellationToken);
            }

            #endregion

            #region DHT11

            //using var dht11 = new Dht11(_pin);

            //while (!cancellationToken.IsCancellationRequested)
            //{
            //    try
            //    {
            //        if (dht11.TryReadHumidity(out var humidity) && dht11.TryReadTemperature(out var temperature))
            //        {
            //            sensorData.Data.Add("humidity", humidity.Value);
            //            sensorData.Data.Add("temperature", temperature.Value);

            //            DataReceived?.Invoke(sensorData);
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error reading DHT sensor");
            //        }
            //    }
            //    catch (Exception)
            //    { }

            //    await Task.Delay(2000, cancellationToken);
            //}

            #endregion
#endif
        }
    }
}
