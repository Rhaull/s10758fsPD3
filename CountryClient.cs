using System.Net.Http.Json;
using System.Text.Json;

public interface ICountryClient
{
    Task<CountryData?> GetCountryByNameAsync(string name);
}

public class CountryClient(HttpClient httpClient) : ICountryClient
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<CountryData?> GetCountryByNameAsync(string name)
    {
        // API RestCountries zwraca zawsze listę, nawet dla jednego wyniku
        var response = await httpClient.GetAsync($"name/{name}");
        
        if (!response.IsSuccessStatusCode) return null;

        var list = await response.Content.ReadFromJsonAsync<List<CountryData>>(_options);
        return list?.FirstOrDefault();
    }
}

public record CountryData(
    NameInfo Name,
    long Population,
    string Region,
    List<string>? Capital,
    Dictionary<string, Currency>? Currencies
);

public record NameInfo(string Common, string Official);
public record Currency(string Name, string Symbol);