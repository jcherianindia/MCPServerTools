using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;
using System.Globalization;

namespace MCPServer
{
 [McpServerToolType]
    [Description("Tool for searching CRM by phone")]
    public class SearchByPhoneTools 
    {
        private readonly HttpClient _httpClient;

        public SearchByPhoneTools(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public string Name => "crm";

        [McpServerTool]
        [Description("Search CRM by phone number")]
        public async Task<string> SearchByPhoneAsync(string phone)
        {


            var url = $"http://newdayfinancialapi.dev01.venturetechsolutions.com/SearchByPhone?apiKey=e6fa3161ffb546e8873059ac131f5d27&ApplicationName=IR&phone={phone}";
  
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return $"CRM API returned error: {response.StatusCode}";

            var json = await response.Content.ReadAsStringAsync();

            return json;
        }
    }
}