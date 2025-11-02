// MC-klass som ärver från Vehicle
// En motorcykel tar 2 storleksenheter (halva platsen)

namespace PragueParking.Core.Models
{
    public class MC : Vehicle
    {
        // MC har storlek 2 (tar halva platsen)
        public override int Size => 2;

        // Definierar att detta är en motorcykel
        public override VehicleType Type => VehicleType.MC;

        // Konstruktor som anropar basklassens konstruktor
        public MC(string registrationNumber) : base(registrationNumber)
        {
        }
    }
}