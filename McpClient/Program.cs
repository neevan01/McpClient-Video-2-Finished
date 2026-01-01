using System.Text.Json;

Console.WriteLine("MCP Client Starting...");

using var client = new McpClient.Client.McpClient();

// Connect to the MCP server
await client.ConnectAsync("path/to/mcp_server_executable", Array.Empty<string>());
Console.WriteLine("Connected to MCP server.");

//Initialize the client
var initResult = await client.InitializeAsync();
Console.WriteLine("Client initialized.");
if (initResult.HasValue)
{
    Console.WriteLine(JsonSerializer.Serialize(initResult.Value, new JsonSerializerOptions { WriteIndented = true }));
}

// List tools
var tools = await client.ListToolAsync();
Console.WriteLine("\nAvailable tools:");
if (tools.HasValue)
{
    Console.WriteLine(JsonSerializer.Serialize(tools.Value, new JsonSerializerOptions { WriteIndented = true }));
}

// Call a tool
var result = await client.CallToolAsync("echo", new Dictionary<string, object> { ["message"] = "Hello MCP!" });
Console.WriteLine("\nTool result:");
if (result.HasValue)
{
    Console.WriteLine(JsonSerializer.Serialize(result.Value, new JsonSerializerOptions { WriteIndented = true }));
}

Console.WriteLine("\nDone!");