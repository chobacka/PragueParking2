// Huvudklassen som representerar hela parkeringshuset
// Hanterar alla parkeringsplatser och fordonoperationer

using System.Collections.Generic;
using System.Linq;

namespace PragueParking.Core.Models
{
    public class ParkingGarage
    {
        // Lista med alla parkeringsplatser i garaget
        public List<ParkingSpot> ParkingSpots { get; set; }

        // Dictionary som anger max antal fordon per plats för varje fordonstyp
        // Car: 1 bil per plats, MC: 2 motorcyklar per plats
        public Dictionary<VehicleType, int> MaxVehiclesPerSpot { get; set; }

        // Konstruktor - skapar ett nytt parkeringshus med angett antal platser
        public ParkingGarage(int numberOfSpots = 100)
        {
            // Skapar alla parkeringsplatser
            ParkingSpots = new List<ParkingSpot>();
            for (int i = 1; i <= numberOfSpots; i++)
            {
                ParkingSpots.Add(new ParkingSpot(i));
            }

            // Konfigurerar regler för max antal fordon per plats
            MaxVehiclesPerSpot = new Dictionary<VehicleType, int>
            {
                { VehicleType.Car, 1 },  // Max 1 bil per plats
                { VehicleType.MC, 2 }    // Max 2 MC per plats
            };
        }

        // Försöker parkera ett fordon på första lediga platsen
        // Returnerar true om parkeringen lyckades
        public bool ParkVehicle(Vehicle vehicle)
        {
            // Loopar genom alla platser tills vi hittar en ledig
            foreach (var spot in ParkingSpots)
            {
                // Kontrollerar om fordonet får plats (storleksmässigt)
                if (spot.CanFit(vehicle))
                {
                    // Räknar hur många fordon av samma typ som redan står där
                    var vehiclesOfSameType = spot.ParkedVehicles.Count(v => v.Type == vehicle.Type);

                    // Kontrollerar om vi kan ha fler fordon av denna typ
                    if (vehiclesOfSameType < MaxVehiclesPerSpot[vehicle.Type])
                    {
                        spot.AddVehicle(vehicle);
                        return true;
                    }
                }
            }
            return false; // Ingen ledig plats hittades
        }

        // Checkar ut ett fordon baserat på registreringsnummer
        // Returnerar en tuple med: (lyckades, fordon, platsnummer)
        public (bool success, Vehicle vehicle, int spotNumber) CheckOutVehicle(string registrationNumber)
        {
            // Söker genom alla platser efter fordonet
            foreach (var spot in ParkingSpots)
            {
                var vehicle = spot.GetVehicle(registrationNumber);
                if (vehicle != null)
                {
                    // Fordon hittat - ta bort det från platsen
                    spot.RemoveVehicle(registrationNumber);
                    return (true, vehicle, spot.SpotNumber);
                }
            }
            // Fordonet hittades inte
            return (false, null, 0);
        }

        // Söker efter ett fordon och returnerar vilket platsnummer det står på
        public (bool found, int spotNumber) FindVehicle(string registrationNumber)
        {
            foreach (var spot in ParkingSpots)
            {
                if (spot.GetVehicle(registrationNumber) != null)
                {
                    return (true, spot.SpotNumber);
                }
            }
            return (false, 0);
        }

        // Flyttar ett fordon från nuvarande plats till en ny plats
        public bool MoveVehicle(string registrationNumber, int targetSpotNumber)
        {
            // Hitta fordonet först
            var (found, currentSpot) = FindVehicle(registrationNumber);

            // Validera att fordonet finns och målplatsen är giltig
            if (!found || targetSpotNumber < 1 || targetSpotNumber > ParkingSpots.Count)
            {
                return false;
            }

            // Hämta fordonet och målplatsen
            var spot = ParkingSpots[currentSpot - 1];
            var vehicle = spot.GetVehicle(registrationNumber);
            var targetSpot = ParkingSpots[targetSpotNumber - 1];

            // Kontrollera om fordonet får plats på målplatsen
            if (targetSpot.CanFit(vehicle))
            {
                // Flytta fordonet
                spot.RemoveVehicle(registrationNumber);
                targetSpot.AddVehicle(vehicle);
                return true;
            }
            return false;
        }

        // Räknar antalet upptagna platser (platser som har minst ett fordon)
        public int GetOccupiedSpots()
        {
            return ParkingSpots.Count(s => !s.IsEmpty);
        }

        // Räknar totalt antal parkerade fordon
        public int GetTotalParkedVehicles()
        {
            return ParkingSpots.Sum(s => s.ParkedVehicles.Count);
        }
    }
}