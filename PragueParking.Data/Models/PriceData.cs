// Klass som håller prisdata från prislistan
// Används när vi läser prices.txt filen

using System.Collections.Generic;

namespace PragueParking.Data.Models
{
    public class PriceData
    {
        // Dictionary med priser: "Car" => 20, "MC" => 10
        public Dictionary<string, int> Prices { get; set; }

        // Antal gratis minuter vid parkering
        public int FreeMinutes { get; set; } = 10;

        // Konstruktor - sätter standardvärden
        public PriceData()
        {
            Prices = new Dictionary<string, int>
            {
                { "Car", 20 },
                { "MC", 10 }
            };
        }
    }
}