using Microsoft.Extensions.DependencyInjection;

namespace RaspberryPiData.DependencyInjection
{
    public class DependencyInjection
    {
        private static readonly IServiceCollection _services = new ServiceCollection();
        public static IServiceProvider ServiceProvider { get; private set; }
        public static void InitializeServices()
        {
            ServiceProvider = _services.BuildServiceProvider();
        }

        public static void AddSingletonDependency<I, T>() where I : class where T : class, I
        {
            _services.AddSingleton<I, T>();
        }

        public static void AddSingletonDependency<T>() where T : class
        {
            _services.AddSingleton<T>();
        }

        public static void AddSingletonDependency<TInterface>(TInterface instance) where TInterface : class
        {
            _services.AddSingleton(instance);
        }
    }
}
