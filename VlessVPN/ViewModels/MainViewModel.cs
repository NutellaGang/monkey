using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using VlessVPN.Models;
using VlessVPN.Services;
using System.Collections.Generic; // Added for List

namespace VlessVPN.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly VpnService _vpnService;
        private readonly ILogger<MainViewModel> _logger;
        private bool _isConnected = false;
        private string _serverAddress = "";
        private int _serverPort = 443;
        private string _userId = "";
        private string _encryption = "none";
        private string _network = "tcp";
        private string _security = "none";
        private string _statusMessage = "Ready to connect";

        public MainViewModel(VpnService vpnService, ILogger<MainViewModel> logger)
        {
            _vpnService = vpnService;
            _logger = logger;

            ConnectCommand = new RelayCommand(async () => await ConnectAsync(), () => !IsConnected);
            DisconnectCommand = new RelayCommand(async () => await DisconnectAsync(), () => IsConnected);

            _vpnService.ConnectionStatusChanged += OnConnectionStatusChanged;
            _vpnService.LogMessageReceived += OnLogMessageReceived;
        }

        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                if (_isConnected != value)
                {
                    _isConnected = value;
                    OnPropertyChanged();
                    ((RelayCommand)ConnectCommand).RaiseCanExecuteChanged();
                    ((RelayCommand)DisconnectCommand).RaiseCanExecuteChanged();
                }
            }
        }

        public string ServerAddress
        {
            get => _serverAddress;
            set
            {
                if (_serverAddress != value)
                {
                    _serverAddress = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ServerPort
        {
            get => _serverPort;
            set
            {
                if (_serverPort != value)
                {
                    _serverPort = value;
                    OnPropertyChanged();
                }
            }
        }

        public string UserId
        {
            get => _userId;
            set
            {
                if (_userId != value)
                {
                    _userId = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Encryption
        {
            get => _encryption;
            set
            {
                if (_encryption != value)
                {
                    _encryption = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Network
        {
            get => _network;
            set
            {
                if (_network != value)
                {
                    _network = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Security
        {
            get => _security;
            set
            {
                if (_security != value)
                {
                    _security = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<string> LogMessages { get; } = new ObservableCollection<string>();

        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }

        private async Task ConnectAsync()
        {
            try
            {
                StatusMessage = "Connecting...";
                _logger.LogInformation("Attempting to connect to {Server}:{Port}", ServerAddress, ServerPort);

                var config = CreateVlessConfig();
                var success = await _vpnService.ConnectAsync(config);

                if (success)
                {
                    StatusMessage = "Connected";
                    _logger.LogInformation("Successfully connected to VPN");
                }
                else
                {
                    StatusMessage = "Connection failed";
                    _logger.LogError("Failed to connect to VPN");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = "Connection error";
                _logger.LogError(ex, "Error during connection attempt");
            }
        }

        private async Task DisconnectAsync()
        {
            try
            {
                StatusMessage = "Disconnecting...";
                await _vpnService.DisconnectAsync();
                StatusMessage = "Disconnected";
                _logger.LogInformation("VPN disconnected");
            }
            catch (Exception ex)
            {
                StatusMessage = "Disconnection error";
                _logger.LogError(ex, "Error during disconnection");
            }
        }

        private VlessConfig CreateVlessConfig()
        {
            return new VlessConfig
            {
                Log = new LogConfig
                {
                    LogLevel = "info"
                },
                Inbounds = new List<InboundConfig>
                {
                    new InboundConfig
                    {
                        Port = 1080,
                        Protocol = "socks",
                        Settings = new InboundSettings
                        {
                            Auth = "noauth",
                            Udp = true,
                            Ip = "127.0.0.1"
                        }
                    }
                },
                Outbounds = new List<OutboundConfig>
                {
                    new OutboundConfig
                    {
                        Protocol = "vless",
                        Settings = new OutboundSettings
                        {
                            VNext = new List<VNextConfig>
                            {
                                new VNextConfig
                                {
                                    Address = ServerAddress,
                                    Port = ServerPort,
                                    Users = new List<UserConfig>
                                    {
                                        new UserConfig
                                        {
                                            Id = UserId,
                                            Encryption = Encryption
                                        }
                                    }
                                }
                            }
                        },
                        StreamSettings = new StreamSettings
                        {
                            Network = Network,
                            Security = Security
                        }
                    }
                }
            };
        }

        private void OnConnectionStatusChanged(object? sender, bool isConnected)
        {
            IsConnected = isConnected;
        }

        private void OnLogMessageReceived(object? sender, string message)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                LogMessages.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
                if (LogMessages.Count > 100)
                {
                    LogMessages.RemoveAt(0);
                }
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public async void Execute(object? parameter)
        {
            await _execute();
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}