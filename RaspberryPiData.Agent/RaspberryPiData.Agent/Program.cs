using Microsoft.Extensions.DependencyInjection;
using RaspberryPiData.Core.Constants;
using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.DependencyInjection;
using RaspberryPiData.IoT;
using RaspberryPiData.Services;

Configurations.AddConfiguration(Constants.ApiScheme, "http://");
Configurations.AddConfiguration(Constants.ApiHost, "192.168.242.153:7246");
Configurations.AddConfiguration(Constants.ApiTemperaturePath, "api/data/sensordata");

DependencyInjection.AddSingletonDependency<IDataAccess, DataAccess>();
DependencyInjection.AddSingletonDependency<IProcessDataService, ProcessDataService>();
DependencyInjection.InitializeServices();

var service = DependencyInjection.ServiceProvider.GetRequiredService<IProcessDataService>();

await service.StartReadingDataAsync();

Console.ReadLine();

service.StopReadingData();