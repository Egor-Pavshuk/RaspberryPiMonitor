using RaspberryPiData.Core.Models;
using RaspberryPiData.Infrastructure.SignalR;
using RaspberryPiData.ViewModels.MVVM;
using System.ComponentModel;
using System.Media;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace RaspberryPiData.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataHubClient _dataHubClient;
        public event PropertyChangedEventHandler? PropertyChanged;

        private bool _isNotificationAccepted;
        private bool _isTextBoxeaActive;
        private double _currentTemperature;
        private double _maxTemperature;
        private double _minTemperature;
        private string _currentBackgroundColor;

        public ICommand SetTemperatureLimitsCommand { get; private set; }

        public bool IsTextBoxeaActive
        {
            get => _isTextBoxeaActive;
            set
            {
                if (_isTextBoxeaActive != value)
                {
                    _isTextBoxeaActive = value;
                    OnPropertyChanged();
                }
            }
        }

        public double CurrentTemperature
        {
            get => _currentTemperature;
            set
            {
                _currentTemperature = value;
                OnPropertyChanged();
            }
        }

        public double MaxTemperature
        {
            get => _maxTemperature;
            set
            {
                _maxTemperature = value;

                MaxValidation();
                ChangeBackgroundColor();

                OnPropertyChanged();
            }
        }

        public double MinTemperature
        {
            get => _minTemperature;
            set
            {
                _minTemperature = value;

                MinValidation();
                ChangeBackgroundColor();

                OnPropertyChanged();
            }
        }

        public string CurrentBackgroundColor
        {
            get => _currentBackgroundColor;
            set
            {
                if (_currentBackgroundColor != value)
                {
                    _currentBackgroundColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public MainViewModel(DataHubClient dataHubClient)
        {
            _dataHubClient = dataHubClient;
            _dataHubClient.TemperatureReceived += OnTemperatureReceived;

            _currentBackgroundColor = "#ffffff";
            IsTextBoxeaActive = true;

            SetTemperatureLimitsCommand = new RelayCommand(SetTemperatureLimits);

            Task.Run(async () =>
            {
                try
                {
                    await _dataHubClient.StartAsync();
                }
                catch (Exception)
                { }
            });
        }

        private void OnTemperatureReceived(SensorData data)
        {
            if (data.Data.TryGetValue("temperature", out double value))
            {
                CurrentTemperature = value;

                ChangeBackgroundColor();
            }
        }

        private void SetTemperatureLimits(object sender)
        {
            IsTextBoxeaActive = !IsTextBoxeaActive;
        }

        private void ChangeBackgroundColor()
        {
            if (CurrentTemperature > MaxTemperature)
            {
                CurrentBackgroundColor = "#fcbb60";
                if (!_isNotificationAccepted)
                {
                    SystemSounds.Beep.Play();
                    _isNotificationAccepted = true; //todo
                }
            }
            else if (CurrentTemperature < MinTemperature)
            {
                CurrentBackgroundColor = "#60cdfc";
                if (!_isNotificationAccepted)
                {
                    SystemSounds.Beep.Play();
                    _isNotificationAccepted = true; //todo
                }
            }
            else
            {
                CurrentBackgroundColor = "#ffffff";
                _isNotificationAccepted = false; //todo
            }
        }

        private void MinValidation()
        {
            if (MinTemperature > MaxTemperature)
            {
                MaxTemperature = MinTemperature;
            }
        }

        private void MaxValidation()
        {
            if (MinTemperature > MaxTemperature)
            {
                MinTemperature = MaxTemperature;
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

}
