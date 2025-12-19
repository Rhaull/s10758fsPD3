public class AnalysisService(ICountryClient countryClient, IChatClient aiClient)
{
    public async Task<string> GenerateEconomicReport(string countryName)
    {
        var data = await countryClient.GetCountryByNameAsync(countryName);

        if (data == null) return "Nie znaleziono takiego kraju w bazie danych.";

        var currency = data.Currencies?.Values.FirstOrDefault()?.Name ?? "nieznana";
        var capital = data.Capital?.FirstOrDefault() ?? "brak danych";

        var prompt = $@"
            Wciel się w rolę analityka ekonomicznego.
            Otrzymałeś następujące dane na temat kraju:
            - Nazwa: {data.Name.Official}
            - Region: {data.Region}
            - Stolica: {capital}
            - Populacja: {data.Population}
            - Waluta: {currency}

            Napisz krótki, profesjonalny akapit (maksymalnie 3-4 zdania) w języku polskim, 
            oceniający potencjał tego kraju na podstawie jego wielkości (populacji) i położenia.
        ";

        return await aiClient.AnalyzeAsync(prompt);
    }
}