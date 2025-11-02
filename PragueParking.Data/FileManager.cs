// Hanterar all filhantering: läsa/skriva JSON och textfiler
// Detta är vårt "Data Access Layer" (DAL)

using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using PragueParking.Data.Models;

namespace PragueParking.Data
{
    public class FileManager
    {
        // Filnamn för olika datafiler
        private const string DataFileName = "parking_data.json";
        private const string ConfigFileName = "config.json";
        private const string PriceFileName = "prices.txt";

        // Sparar parkeringsdata till JSON-fil
        // Generic metod - kan spara vilken typ av data som helst
        public void SaveParkingData<T>(T data)
        {
            try
            {
                // Konfigurerar JSON-serialisering
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,  // Snygg formatering med indrag
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase  // camelCase för properties
                };

                // Konverterar objektet till JSON-sträng
                string jsonString = JsonSerializer.Serialize(data, options);

                // Skriver till fil (skapas i bin/Debug/net8.0 mappen)
                File.WriteAllText(DataFileName, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sparande av data: {ex.Message}");
            }
        }

        // Läser parkeringsdata från JSON-fil
        // Generic metod - kan läsa vilken typ som helst
        public T LoadParkingData<T>() where T : new()
        {
            try
            {
                // Kontrollera om filen finns
                if (File.Exists(DataFileName))
                {
                    // Läs innehållet
                    string jsonString = File.ReadAllText(DataFileName);

                    // Konfigurera deserialisering
                    var options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };

                    // Konvertera JSON till objekt
                    return JsonSerializer.Deserialize<T>(jsonString, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid inläsning av data: {ex.Message}");
            }

            // Returnera nytt tomt objekt om filen inte finns eller fel uppstår
            return new T();
        }

        // Läser konfigurationsfilen (config.json)
        public ConfigData LoadConfig()
        {
            try
            {
                // Om filen inte finns, skapa en med standardvärden
                if (!File.Exists(ConfigFileName))
                {
                    var defaultConfig = new ConfigData();
                    SaveConfig(defaultConfig);
                    return defaultConfig;
                }

                // Läs och deserialisera filen
                string jsonString = File.ReadAllText(ConfigFileName);
                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };
                return JsonSerializer.Deserialize<ConfigData>(jsonString, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid inläsning av konfiguration: {ex.Message}");
                return new ConfigData();
            }
        }

        // Sparar konfigurationsdata till config.json
        public void SaveConfig(ConfigData config)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string jsonString = JsonSerializer.Serialize(config, options);
                File.WriteAllText(ConfigFileName, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sparande av konfiguration: {ex.Message}");
            }
        }

        // Läser prislistan från prices.txt
        // Parsear textfilen rad för rad
        public PriceData LoadPrices()
        {
            try
            {
                // Om filen inte finns, skapa en med standardvärden
                if (!File.Exists(PriceFileName))
                {
                    CreateDefaultPriceFile();
                }

                var priceData = new PriceData();
                var lines = File.ReadAllLines(PriceFileName);

                // Gå igenom varje rad i filen
                foreach (var line in lines)
                {
                    // Hoppa över tomma rader och kommentarer (rader som börjar med #)
                    if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                        continue;

                    // Dela upp raden vid '=' tecknet
                    // Format: "Car = 20" blir ["Car", "20"]
                    var parts = line.Split('=');
                    if (parts.Length == 2)
                    {
                        var key = parts[0].Trim();  // "Car"

                        // Försök konvertera värdet till int
                        if (int.TryParse(parts[1].Trim(), out int value))
                        {
                            // Specialhantering för FreeMinutes
                            if (key == "FreeMinutes")
                            {
                                priceData.FreeMinutes = value;
                            }
                            else
                            {
                                // Lägg till i prislistan
                                priceData.Prices[key] = value;
                            }
                        }
                    }
                }

                return priceData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid inläsning av priser: {ex.Message}");
                return new PriceData();
            }
        }

        // Skapar en standardprislista-fil med förklaring
        private void CreateDefaultPriceFile()
        {
            var content = @"# Prague Parking Price List
# Format: VehicleType = Price per hour in CZK
# Lines starting with # are comments

# Free parking time
FreeMinutes = 10

# Vehicle prices per hour
Car = 20
MC = 10
";
            File.WriteAllText(PriceFileName, content);
        }
    }
}
