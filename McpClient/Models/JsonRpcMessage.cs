using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace McpClient.Models
{
    public record JsonRpcRequest
    {
        public string JsonRpc { get; init; } = "2.0";
        public object? Id { get; init; }
        public string Method { get; init; } = "";
        public JsonElement? Params { get; init; }
    }

    public record JsonRpcResponse
    {
        public string JsonRpc { get; init; } = "2.0";
        public object? Id { get; init; }
        public object? Result { get; init; }
        public JsonRpcError? Error { get; init; }
    }

    public record JsonRpcError
    {
        public int Code { get; init; }
        public string Message { get; init; } = "";
    }
}
