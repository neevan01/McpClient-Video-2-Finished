using McpClient.Models;
using System.Diagnostics;
using System.Text.Json;

namespace McpClient.Transport
{
    public class StdioTransport : IDisposable
    {
        private Process? _process;
        private readonly JsonSerializerOptions _jsonOptios = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public async Task StartAsync(string serverPath, string[] args)
        {
            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = serverPath,
                    Arguments = string.Join(' ', args),
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            _process.Start();
        }

        public async Task SendAsync(JsonRpcRequest request)
        {
            if (_process?.StandardInput == null) return;

            var json = JsonSerializer.Serialize(request, _jsonOptios);
            await _process.StandardInput.WriteLineAsync(json);
            await _process.StandardInput.FlushAsync();
        }

        public async Task<JsonRpcResponse?> ReceiveAsync()
        {
            if (_process?.StandardOutput == null) return null;

            var line = await _process.StandardOutput.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) return null;

            return JsonSerializer.Deserialize<JsonRpcResponse>(line, _jsonOptios);
        }

        public void Dispose()
        {
            if(_process != null)
            {
                try
                {
                    if (!_process.HasExited)
                    {
                        _process.Kill();
                    }
                }
                catch { }

                _process.Dispose();
            }
        }
    }
}
