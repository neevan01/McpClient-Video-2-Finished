using McpClient.Models;
using McpClient.Transport;
using System.Text.Json;

namespace McpClient.Client
{
    public class McpClient : IDisposable
    {
        private readonly StdioTransport _transport = new();
        private int _nextId = 1;

        public async Task ConnectAsync(string serverPath, string[] args)
        {
            await _transport.StartAsync(serverPath, args);
        }

        public async Task<JsonElement?> InitializeAsync()
        {
            var paramObj = new
            {
                protocolVersion = "2024-11-05",
                clientInfo = new
                {
                    name = "McpClient",
                    version = "1.0.0"
                },
                capabilities = new { }
            };

            var request = new JsonRpcRequest
            {
                Id = _nextId++,
                Method = "initialize",
                Params = JsonSerializer.SerializeToElement(paramObj)
            };

            await _transport.SendAsync(request);
            var response = await _transport.ReceiveAsync();

            return response?.Result as JsonElement?;
        }


        public async Task<JsonElement?> ListToolAsync()
        {
            var request = new JsonRpcRequest
            {
                Id = _nextId++,
                Method = "tools/list"
            };

            await _transport.SendAsync(request);
            var response = await _transport.ReceiveAsync();

            return response?.Result as JsonElement?;
        }

        public async Task<JsonElement?> CallToolAsync(string name, Dictionary<string, object> arguments)
        {
            var paramObj = new { name, arguments };
            var request = new JsonRpcRequest
            {
                Id = _nextId++,
                Method = "tools/call",
                Params = JsonSerializer.SerializeToElement(paramObj)
            };

            await _transport.SendAsync(request);
            var response = await _transport.ReceiveAsync();

            return response?.Result as JsonElement?;
        }
        public void Dispose()
        {
            _transport.Dispose();
        }
    }
}
