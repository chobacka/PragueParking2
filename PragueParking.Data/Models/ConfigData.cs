// Klass som representerar konfigurationsdata för systemet
// Används för att serialisera/deserialisera config.json

using System.Collections.Generic;

namespace PragueParking.Data.Models
{
    public class ConfigData
    {
        // Antal parkeringsplatser i garaget
        public int NumberOfSpots { get; set; } = 100;

        // Max antal fordon per plats för varje fordonstyp
        public Dictionary<string, int> MaxVehiclesPerSpot { get; set; }

        // Pris per timme för varje fordonstyp (i CZK)
        public Dictionary<string, int> PricePerHour { get; set; }

        // Konstruktor - sätter standardvärden
        public ConfigData()
        {
            MaxVehiclesPerSpot = new Dictionary<string, int>
            {
                { "Car", 1 },
                { "MC", 2 }
            };

            PricePerHour = new Dictionary<string, int>
            {
                { "Car", 20 },
                { "MC", 10 }
            };
        }
    }
}