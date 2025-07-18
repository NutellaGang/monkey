using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using VlessVPN.Models;

namespace VlessVPN.Services
{
    public class VpnService : IDisposable
    {
        private readonly ILogger<VpnService> _logger;
        private Process? _xrayProcess;
        private bool _isConnected = false;
        private readonly string _xrayPath;
        private readonly string _configPath;

        public event EventHandler<bool>? ConnectionStatusChanged;
        public event EventHandler<string>? LogMessageReceived;

        public bool IsConnected => _isConnected;

        public VpnService(ILogger<VpnService> logger)
        {
            _logger = logger;
            _xrayPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "xray.exe");
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        }

        public async Task<bool> ConnectAsync(VlessConfig config)
        {
            try
            {
                _logger.LogInformation("Starting VPN connection...");

                // Save configuration to file
                await SaveConfigurationAsync(config);

                // Start Xray process
                await StartXrayProcessAsync();

                // Wait for connection to establish
                await Task.Delay(2000);

                _isConnected = true;
                ConnectionStatusChanged?.Invoke(this, true);
                _logger.LogInformation("VPN connection established successfully");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to establish VPN connection");
                await DisconnectAsync();
                return false;
            }
        }

        public async Task DisconnectAsync()
        {
            try
            {
                _logger.LogInformation("Disconnecting VPN...");

                if (_xrayProcess != null && !_xrayProcess.HasExited)
                {
                    _xrayProcess.Kill();
                    await _xrayProcess.WaitForExitAsync();
                }

                _isConnected = false;
                ConnectionStatusChanged?.Invoke(this, false);
                _logger.LogInformation("VPN disconnected successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during VPN disconnection");
            }
        }

        private async Task SaveConfigurationAsync(VlessConfig config)
        {
            try
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(config, Newtonsoft.Json.Formatting.Indented);
                await File.WriteAllTextAsync(_configPath, json);
                _logger.LogInformation("Configuration saved to {ConfigPath}", _configPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save configuration");
                throw;
            }
        }

        private async Task StartXrayProcessAsync()
        {
            try
            {
                if (!File.Exists(_xrayPath))
                {
                    throw new FileNotFoundException($"Xray executable not found at {_xrayPath}");
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = _xrayPath,
                    Arguments = $"-config={_configPath}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                _xrayProcess = new Process { StartInfo = startInfo };

                _xrayProcess.OutputDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        _logger.LogInformation("Xray: {Message}", e.Data);
                        LogMessageReceived?.Invoke(this, e.Data);
                    }
                };

                _xrayProcess.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        _logger.LogError("Xray Error: {Message}", e.Data);
                        LogMessageReceived?.Invoke(this, $"ERROR: {e.Data}");
                    }
                };

                _xrayProcess.Exited += (sender, e) =>
                {
                    _logger.LogInformation("Xray process exited with code: {ExitCode}", _xrayProcess.ExitCode);
                    _isConnected = false;
                    ConnectionStatusChanged?.Invoke(this, false);
                };

                _xrayProcess.Start();
                _xrayProcess.BeginOutputReadLine();
                _xrayProcess.BeginErrorReadLine();

                _logger.LogInformation("Xray process started with PID: {ProcessId}", _xrayProcess.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start Xray process");
                throw;
            }
        }

        public void Dispose()
        {
            try
            {
                _xrayProcess?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing VPN service");
            }
        }
    }
}