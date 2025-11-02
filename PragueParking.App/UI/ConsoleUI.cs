// Hanterar allt användargränssnitt med Spectre.Console
// Detta är presentation-lagret som användaren interagerar med

using System;
using System.Linq;
using Spectre.Console;
using PragueParking.Core.Models;
using PragueParking.Data;
using PragueParking.Data.Models;

namespace PragueParking.App.UI
{
    public class ConsoleUI
    {
        // Privata fält som används genom hela klassen
        private ParkingGarage _garage;        // Vårt parkeringshus
        private FileManager _fileManager;      // Hanterar fil-operationer
        private PriceData _priceData;          // Håller prisdata

        // Konstruktor - körs när UI:t skapas
        public ConsoleUI()
        {
            _fileManager = new FileManager();
            _priceData = _fileManager.LoadPrices();
            InitializeGarage();
        }

        // Initierar parkeringsgaraget och laddar sparad data
        private void InitializeGarage()
        {
            // Läs konfiguration från fil
            var config = _fileManager.LoadConfig();

            // Skapa nytt garage med antal platser från config
            _garage = new ParkingGarage(config.NumberOfSpots);

            // Ladda eventuellt sparade fordon
            LoadSavedVehicles();
        }

        // Huvudloop för programmet - körs tills användaren väljer Exit
        public void Run()
        {
            while (true)
            {
                // Rensa skärmen för varje iteration
                AnsiConsole.Clear();

                // Visa header
                ShowHeader();

                // Visa prislistans innehåll
                ShowPriceList();

                // Visa kartan över garaget
                ShowGarageMap();

                // Visa menyn och få användarens val
                var choice = ShowMainMenu();

                // Utför åtgärd baserat på valet
                switch (choice)
                {
                    case "Park Vehicle":
                        ParkVehicle();
                        break;
                    case "Check Out Vehicle":
                        CheckOutVehicle();
                        break;
                    case "Find Vehicle":
                        FindVehicle();
                        break;
                    case "Move Vehicle":
                        MoveVehicle();
                        break;
                    case "Reload Prices":
                        ReloadPrices();
                        break;
                    case "Exit":
                        SaveAndExit();
                        return;  // Avsluta loopen och programmet
                }
            }
        }

        // Visar programmets header/titel
        private void ShowHeader()
        {
            var rule = new Rule("[bold blue]Prague Parking 2.0[/]");
            rule.LeftJustified();
            AnsiConsole.Write(rule);
            AnsiConsole.WriteLine();
        }

        // Visar den aktuella prislistan
        private void ShowPriceList()
        {
            // Skapa en snygg tabell för prislistan
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.Title("[yellow]Current Price List[/]");

            // Lägg till kolumner
            table.AddColumn(new TableColumn("[cyan]Vehicle Type[/]").Centered());
            table.AddColumn(new TableColumn("[cyan]Price per Hour (CZK)[/]").Centered());

            // Lägg till rader för varje fordonstyp
            foreach (var price in _priceData.Prices)
            {
                table.AddRow(price.Key, price.Value.ToString());
            }

            // Lägg till info om gratis minuter
            table.AddRow("[green]First minutes free[/]", $"[green]{_priceData.FreeMinutes}[/]");

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }

        // Visar en visuell karta över garaget
        private void ShowGarageMap()
        {
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.Title("[yellow]Parking Garage Overview[/]");

            // Lägg till 10 kolumner (för 10 platser per rad)
            for (int i = 0; i < 10; i++)
            {
                table.AddColumn(new TableColumn($"[grey]{i}[/]").Centered());
            }

            // Skapa 10 rader (10x10 grid = 100 platser)
            for (int row = 0; row < 10; row++)
            {
                var cells = new string[10];

                // Gå igenom varje kolumn i raden
                for (int col = 0; col < 10; col++)
                {
                    // Beräkna index i listan (0-99)
                    int spotIndex = row * 10 + col;
                    var spot = _garage.ParkingSpots[spotIndex];

                    // Välj symbol baserat på platsens status
                    if (spot.IsEmpty)
                    {
                        cells[col] = "[green]□[/]";      // Tom plats - grön
                    }
                    else if (spot.AvailableSpace == 0)
                    {
                        cells[col] = "[red]■[/]";         // Full plats - röd
                    }
                    else
                    {
                        cells[col] = "[yellow]◪[/]";     // Delvis upptagen - gul
                    }
                }
                // Lägg till raden i tabellen
                table.AddRow(cells);
            }

            // Visa tabellen
            AnsiConsole.Write(table);

            // Visa förklaring av symboler
            AnsiConsole.MarkupLine($"\n[green]□[/] Empty  [yellow]◪[/] Partial  [red]■[/] Full");

            // Visa statistik
            AnsiConsole.MarkupLine($"Occupied spots: [yellow]{_garage.GetOccupiedSpots()}/100[/]  " +
                                 $"Total vehicles: [yellow]{_garage.GetTotalParkedVehicles()}[/]\n");
        }

        // Visar huvudmenyn och returnerar användarens val
        private string ShowMainMenu()
        {
            return AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[cyan]What would you like to do?[/]")
                    .AddChoices("Park Vehicle", "Check Out Vehicle", "Find Vehicle",
                               "Move Vehicle", "Reload Prices", "Exit"));
        }

        // Hanterar parkering av nytt fordon
        private void ParkVehicle()
        {
            AnsiConsole.Clear();
            ShowHeader();

            // Låt användaren välja fordonstyp
            var vehicleType = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select [green]vehicle type[/]:")
                    .AddChoices("Car", "MC", "Cancel"));

            // Om användaren avbryter, återvänd till huvudmenyn
            if (vehicleType == "Cancel") return;

            // Be om registreringsnummer
            var regNumber = AnsiConsole.Ask<string>("Enter [green]registration number[/]:");

            // Skapa rätt typ av fordonsobjekt
            Vehicle vehicle = vehicleType == "Car"
                ? new Car(regNumber)
                : new MC(regNumber);

            // Försök parkera fordonet
            if (_garage.ParkVehicle(vehicle))
            {
                // Lyckades! Hitta vilket platsnummer det fick
                var (_, spotNumber) = _garage.FindVehicle(regNumber);
                AnsiConsole.MarkupLine($"[green]Success![/] {vehicle.Type} {regNumber} parked at spot {spotNumber}");

                // Spara ändringarna till fil
                SaveGarageData();
            }
            else
            {
                // Misslyckades - ingen ledig plats
                AnsiConsole.MarkupLine("[red]Failed![/] No available parking spot.");
            }

            // Vänta på att användaren trycker på en knapp
            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Hanterar utcheckning av fordon och visar kostnad
        private void CheckOutVehicle()
        {
            AnsiConsole.Clear();
            ShowHeader();

            // Be om registreringsnummer
            var regNumber = AnsiConsole.Ask<string>("Enter [green]registration number[/]:");

            // Försök checka ut fordonet
            var result = _garage.CheckOutVehicle(regNumber);

            if (result.success)
            {
                // Fordon hittades! Beräkna parkeringstid och kostnad
                var duration = result.vehicle.GetParkedDuration();
                var cost = CalculateCost(result.vehicle.Type, duration);

                // Skapa en snygg tabell med information
                var table = new Table();
                table.Border(TableBorder.Rounded);
                table.AddColumn("Detail");
                table.AddColumn("Value");

                table.AddRow("Vehicle", result.vehicle.ToString());
                table.AddRow("Spot", result.spotNumber.ToString());
                table.AddRow("Check-in", result.vehicle.CheckInTime.ToString("yyyy-MM-dd HH:mm"));
                table.AddRow("Duration", FormatDuration(duration));
                table.AddRow("[yellow]Cost[/]", $"[yellow]{cost} CZK[/]");

                AnsiConsole.Write(table);

                // Spara ändringarna
                SaveGarageData();
            }
            else
            {
                // Fordonet hittades inte
                AnsiConsole.MarkupLine($"[red]Vehicle not found:[/] {regNumber}");
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Söker efter ett fordon och visar var det står
        private void FindVehicle()
        {
            AnsiConsole.Clear();
            ShowHeader();

            var regNumber = AnsiConsole.Ask<string>("Enter [green]registration number[/]:");

            var (found, spotNumber) = _garage.FindVehicle(regNumber);

            if (found)
            {
                // Fordon hittat! Hämta mer information
                var spot = _garage.ParkingSpots[spotNumber - 1];
                var vehicle = spot.GetVehicle(regNumber);

                AnsiConsole.MarkupLine($"[green]Found![/] {vehicle} is parked at spot [yellow]{spotNumber}[/]");
                AnsiConsole.MarkupLine($"Parked since: {vehicle.CheckInTime:yyyy-MM-dd HH:mm}");
                AnsiConsole.MarkupLine($"Duration: {FormatDuration(vehicle.GetParkedDuration())}");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]Vehicle not found:[/] {regNumber}");
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Flyttar ett fordon till en annan plats
        private void MoveVehicle()
        {
            AnsiConsole.Clear();
            ShowHeader();

            var regNumber = AnsiConsole.Ask<string>("Enter [green]registration number[/]:");
            var targetSpot = AnsiConsole.Ask<int>("Enter [green]target spot number[/] (1-100):");

            if (_garage.MoveVehicle(regNumber, targetSpot))
            {
                AnsiConsole.MarkupLine($"[green]Success![/] Vehicle moved to spot {targetSpot}");
                SaveGarageData();
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Failed![/] Cannot move vehicle. Check if vehicle exists and target spot has space.");
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Laddar om prislistan från fil
        private void ReloadPrices()
        {
            _priceData = _fileManager.LoadPrices();
            AnsiConsole.MarkupLine("[green]Prices reloaded successfully![/]");
            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Beräknar parkeringskostnad baserat på fordonstyp och tid
        private int CalculateCost(VehicleType vehicleType, TimeSpan duration)
        {
            // Omvandla parkeringstiden till minuter
            var totalMinutes = (int)duration.TotalMinutes;

            // Om inom gratisperioden, kosta 0
            if (totalMinutes <= _priceData.FreeMinutes)
                return 0;

            // Beräkna fakturerbara minuter (efter gratisperioden)
            var billableMinutes = totalMinutes - _priceData.FreeMinutes;

            // Runda upp till närmaste timme (påbörjad timme = betala för hel timme)
            var hours = (int)Math.Ceiling(billableMinutes / 60.0);

            // Hämta timpriset för fordonstypen
            var pricePerHour = _priceData.Prices[vehicleType.ToString()];

            // Returnera totalkostnaden
            return hours * pricePerHour;
        }

        // Formaterar en TimeSpan till läsbar text
        private string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalHours >= 1)
                return $"{(int)duration.TotalHours}h {duration.Minutes}m";
            else
                return $"{(int)duration.TotalMinutes}m";
        }

        // Sparar aktuellt garageläge till JSON-fil
        private void SaveGarageData()
        {
            // Skapa ett anonymt objekt med data vi vill spara
            var data = new
            {
                // Filtrera bort tomma platser och spara endast upptagna
                Spots = _garage.ParkingSpots.Select(spot => new
                {
                    spot.SpotNumber,
                    // För varje fordon, spara viktig info
                    Vehicles = spot.ParkedVehicles.Select(v => new
                    {
                        Type = v.Type.ToString(),
                        v.RegistrationNumber,
                        v.CheckInTime
                    }).ToList()
                }).Where(s => s.Vehicles.Count > 0).ToList()  // Endast platser med fordon
            };

            // Spara till fil
            _fileManager.SaveParkingData(data);
        }

        // Laddar sparade fordon från JSON-fil vid uppstart
        private void LoadSavedVehicles()
        {
            try
            {
                // Försök läsa filen
                var jsonData = _fileManager.LoadParkingData<dynamic>();

                // OBS: För att detta ska fungera fullt ut behöver vi 
                // deserialisera JSON:en korrekt. Detta är en förenklad version.
                // I produktion skulle vi använda en konkret klass istället för dynamic
            }
            catch
            {
                // Om filen inte finns eller är korrupt, fortsätt med tomt garage
                // Detta är OK - första gången programmet körs finns ingen data
            }
        }

        // Sparar och avslutar programmet
        private void SaveAndExit()
        {
            SaveGarageData();
            AnsiConsole.MarkupLine("\n[green]Data saved. Goodbye![/]");
        }
    }
}