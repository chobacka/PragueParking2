// Representerar en enskild parkeringsplats
// Kan innehålla flera fordon om de får plats (t.ex. 2 MC)

using System.Collections.Generic;
using System.Linq;

namespace PragueParking.Core.Models
{
    public class ParkingSpot
    {
        // Platsnummer (1-100)
        public int SpotNumber { get; set; }

        // Maxkapacitet för platsen (standard 4 enheter)
        public int Capacity { get; set; }

        // Lista med alla fordon som står på denna plats
        public List<Vehicle> ParkedVehicles { get; set; }

        // Konstruktor - skapar en ny parkeringsplats
        public ParkingSpot(int spotNumber, int capacity = 4)
        {
            SpotNumber = spotNumber;
            Capacity = capacity;
            ParkedVehicles = new List<Vehicle>();
        }

        // Beräknar hur mycket plats som finns kvar
        // Summar storleken på alla parkerade fordon och drar från kapaciteten
        public int AvailableSpace => Capacity - ParkedVehicles.Sum(v => v.Size);

        // Kontrollerar om ett fordon får plats på platsen
        public bool CanFit(Vehicle vehicle)
        {
            return AvailableSpace >= vehicle.Size;
        }

        // Kontrollerar om platsen är tom
        public bool IsEmpty => ParkedVehicles.Count == 0;

        // Försöker lägga till ett fordon på platsen
        // Returnerar true om det lyckades, annars false
        public bool AddVehicle(Vehicle vehicle)
        {
            if (CanFit(vehicle))
            {
                ParkedVehicles.Add(vehicle);
                return true;
            }
            return false;
        }

        // Tar bort ett fordon från platsen baserat på registreringsnummer
        // Returnerar true om fordonet hittades och togs bort
        public bool RemoveVehicle(string registrationNumber)
        {
            // Letar efter fordonet (case-insensitive sökning)
            var vehicle = ParkedVehicles.FirstOrDefault(v =>
                v.RegistrationNumber.Equals(registrationNumber, System.StringComparison.OrdinalIgnoreCase));

            if (vehicle != null)
            {
                ParkedVehicles.Remove(vehicle);
                return true;
            }
            return false;
        }

        // Hämtar ett fordon från platsen baserat på registreringsnummer
        public Vehicle GetVehicle(string registrationNumber)
        {
            return ParkedVehicles.FirstOrDefault(v =>
                v.RegistrationNumber.Equals(registrationNumber, System.StringComparison.OrdinalIgnoreCase));
        }
    }
}