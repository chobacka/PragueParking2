// Enum som definierar tillgängliga fordonstyper
// Används för att undvika "magic strings" och få typkontroll

namespace PragueParking.Core.Models
{
    public enum VehicleType
    {
        Car,  // Bil
        MC    // Motorcykel
    }
}
