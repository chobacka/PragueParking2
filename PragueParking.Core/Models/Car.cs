// Bil-klass som ärver från Vehicle
// En bil tar 4 storleksenheter (hela parkeringsplatsen)

namespace PragueParking.Core.Models
{
    public class Car : Vehicle
    {
        // Bil har storlek 4 (tar hela platsen)
        public override int Size => 4;

        // Definierar att detta är en bil
        public override VehicleType Type => VehicleType.Car;

        // Konstruktor som anropar basklassens konstruktor
        public Car(string registrationNumber) : base(registrationNumber)
        {
        }
    }
}