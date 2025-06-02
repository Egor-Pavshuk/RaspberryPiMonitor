using System.Configuration;

namespace RaspberryPiData.DependencyInjection
{
    public class Configurations
    {
        public static void AddConfiguration(string? name, string? value)
        {
            try
            {
                var configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var settings = configFile.AppSettings.Settings;

                if (settings[name] == null)
                {
                    settings.Add(name, value);
                }
                else
                {
                    settings[name].Value = value;
                }

                configFile.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
            }
            catch (ConfigurationErrorsException)
            { }
        }

        public static string? GetConfiguration(string? name) 
            => ConfigurationManager.AppSettings.Get(name);
    }
}
