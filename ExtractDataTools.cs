
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;
using System.Globalization;

namespace MCPServer
{
    [McpServerToolType]
    [Description("Tool for extracting data from Natural Language Processing (NLP) systems")]
    public class ExtractDataTools
    {
        private readonly HttpClient _httpClient;

        public ExtractDataTools(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public string Name => "crm";

        [McpServerTool]
        [Description("Extract data base on user input")]
        public async Task<string> ExtractData(string userInput)
        {
            var url = "http://chatgptopenaiapi.dev01.venturetechsolutions.com/ExtractData?ApiKey=3af8aaf00e924c12-bc454e98a0a7f17d&WebApplicationId=ccsusextractdata&SourceApplication=BI%20Team";

            // Create the request payload with PromptOverride included
                        var requestBody = new
            {
                ExtractData = $"{userInput},PromptOverride:You are an extraction assistant. Extract the following fields from the user input:UnsecuredDebt (Yes/No)- PhoneNumber (digits only)- DebtAmount (in numbers, e.g., 15000)- ScheduleDate (YYYY-MM-DD). Return as JSON."
            };


            var jsonContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(requestBody),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            // Make POST request
            var response = await _httpClient.PostAsync(url, jsonContent);

            if (!response.IsSuccessStatusCode)
                return $"ExtractData API returned error: {response.StatusCode}";

            var json = await response.Content.ReadAsStringAsync();
            return json;
        }
    }
}