using System.Net.Http.Json;
using System.Text.Json.Serialization;

public interface IChatClient
{
    Task<string> AnalyzeAsync(string prompt);
}

public class OllamaClient(HttpClient httpClient) : IChatClient
{
    public async Task<string> AnalyzeAsync(string prompt)
    {
        var request = new
        {
            model = "llama3",
            prompt = prompt,
            stream = false
        };

        try
        {
            var response = await httpClient.PostAsJsonAsync("/api/generate", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaResponse>();
            return result?.Response ?? "Brak odpowiedzi od AI.";
        }
        catch (Exception ex)
        {
            return $"Błąd połączenia z Ollama: {ex.Message}. Sprawdź czy Ollama działa.";
        }
    }
}

class OllamaResponse
{
    [JsonPropertyName("response")]
    public string? Response { get; set; }
}