using System;
using System.ComponentModel;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ModelContextProtocol.Server;

namespace JokeServiceToolsServer
{
    [McpServerToolType]
    public class JokeServiceTools
    {
        private readonly HttpClient _client;

        // Inject IHttpClientFactory and create named client "JokeApi"
        public JokeServiceTools(IHttpClientFactory httpClientFactory)
        {

            _client = new HttpClient
            {
                BaseAddress = new Uri("https://official-joke-api.appspot.com/")
            };

        }

        [McpServerTool, Description("Tool for getting random jokes from various categories.")]
        public async Task<object> GetJokeAsync(string? category, CancellationToken ct = default)
        {
            // Official Joke API endpoints:
            // /random_joke
            // /jokes/{type}/random  (type = programming, general, knock-knock)
            HttpResponseMessage resp;

            if (!string.IsNullOrWhiteSpace(category))
            {
                var c = category.Trim().ToLowerInvariant();
                if (c == "tech" || c == "programming")
                {
                    resp = await _client.GetAsync("jokes/programming/random", ct);
                }
                else if (c == "general" || c == "dad")
                {
                    // official-joke-api doesn't have 'dad', try general random
                    resp = await _client.GetAsync("random_joke", ct);
                }
                else
                {
                    // fallback
                    resp = await _client.GetAsync("random_joke", ct);
                }
            }
            else
            {
                resp = await _client.GetAsync("random_joke", ct);
            }

            resp.EnsureSuccessStatusCode();

            await using var stream = await resp.Content.ReadAsStreamAsync(ct);
            var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            string setup = "", punchline = "";

            if (json.RootElement.ValueKind == JsonValueKind.Array)
            {
                var first = json.RootElement[0];
                setup = first.GetProperty("setup").GetString() ?? "";
                punchline = first.GetProperty("punchline").GetString() ?? "";
            }
            else
            {
                var root = json.RootElement;
                setup = root.GetProperty("setup").GetString() ?? "";
                punchline = root.GetProperty("punchline").GetString() ?? "";
            }

            return new
            {
                tool = "getJoke",
                category = category ?? "random",
                setup,
                punchline
            };
        }
    }
}
