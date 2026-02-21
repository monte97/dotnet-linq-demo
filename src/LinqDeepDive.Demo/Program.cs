using LinqDeepDive.Domain;
using LinqDeepDive.Demo.Errors;
using Spectre.Console;

AnsiConsole.Write(new FigletText("LINQ Deep Dive").Color(Color.Cyan1));
AnsiConsole.MarkupLine("[grey]Demo interattiva — errori comuni e soluzioni[/]\n");

var size = AnsiConsole.Prompt(
    new SelectionPrompt<FleetSize>()
        .Title("Seleziona la [green]dimensione del dataset[/]:")
        .AddChoices(FleetSize.Small, FleetSize.Medium, FleetSize.Large));

AnsiConsole.MarkupLine($"\n[yellow]Generazione dati ({size})...[/]");
var data = DataGenerator.Generate(size);
AnsiConsole.MarkupLine($"[green]Veicoli: {data.Vehicles.Count}, Consegne: {data.Deliveries.Count}, " +
                       $"Vincoli: {data.Restrictions.Count}[/]\n");

while (true)
{
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("Quale [green]demo[/] vuoi eseguire?")
            .AddChoices(
                "1. List.Contains vs HashSet",
                "2. Scansione ripetuta vs GroupBy/ToDictionary",
                "3. Triplo nesting vs Pre-indicizzazione",
                "4. Allocazioni inutili vs Lazy + Early exit",
                "Tutti i confronti",
                "Esci"));

    Console.WriteLine();

    switch (choice[0])
    {
        case '1':
            Error1_ListContains.RunComparison(data);
            break;
        case '2':
            Error2_ScanToDictionary.RunComparison(data);
            break;
        case '3':
            Error3_TripleNesting.RunComparison(data);
            break;
        case '4':
            Error4_AllocationsEarlyExit.RunComparison(data);
            break;
        case 'T':
            Error1_ListContains.RunComparison(data);
            Error2_ScanToDictionary.RunComparison(data);
            Error3_TripleNesting.RunComparison(data);
            Error4_AllocationsEarlyExit.RunComparison(data);
            break;
        case 'E':
            return;
    }

    Console.WriteLine();
}
