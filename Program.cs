using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console;

// --- 1. Konfiguracja Hostera i Wstrzykiwanie Zależności (DI) ---

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<ICountryClient, CountryClient>(client =>
{
    client.BaseAddress = new Uri("https://restcountries.com/v3.1/");
});

builder.Services.AddHttpClient<IChatClient, OllamaClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:11434");
    client.Timeout = TimeSpan.FromMinutes(3); // Dajemy AI czas na "myślenie"
});

builder.Services.AddTransient<AnalysisService>();

var app = builder.Build();

// --- 2. Interfejs Użytkownika (Spectre.Console) ---

var service = app.Services.GetRequiredService<AnalysisService>();

AnsiConsole.Write(
    new FigletText("GEO ANALYST")
        .LeftJustified()
        .Color(Color.Teal));

while (true)
{
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[bold]Wybierz działanie:[/]")
            .AddChoices("Analizuj kraj (AI + API)", "Wyjście"));

    if (choice == "Wyjście") break;

    var countryName = AnsiConsole.Ask<string>("Podaj nazwę kraju (po angielsku, np. [green]Poland[/]):");

    await AnsiConsole.Status()
        .Spinner(Spinner.Known.Dots)
        .StartAsync("Przetwarzanie danych i generowanie raportu AI...", async ctx =>
        {
            var report = await service.GenerateEconomicReport(countryName);

            AnsiConsole.MarkupLine($"[bold yellow]Raport dla: {countryName}[/]");
            
            var panel = new Panel(report)
            {
                Border = BoxBorder.Rounded,
                Padding = new Padding(1, 1, 1, 1)
            };
            AnsiConsole.Write(panel);
        });

    AnsiConsole.WriteLine();
}