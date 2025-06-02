using Microsoft.Extensions.DependencyInjection;
using RaspberryPiData.Infrastructure.SignalR;
using RaspberryPiData.ViewModels;

namespace RaspberryPiData.Client
{
    public class ViewModelLocator
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        public static MainViewModel MainViewModel => ServiceProvider.GetRequiredService<MainViewModel>();

        public ViewModelLocator()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddSingleton<MainViewModel>();
            serviceCollection.AddSingleton<DataHubClient>();

            ServiceProvider = serviceCollection.BuildServiceProvider();
        }
    }
}
