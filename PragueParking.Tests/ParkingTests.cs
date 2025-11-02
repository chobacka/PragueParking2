// Enhetstester för att verifiera att koden fungerar korrekt
// Dessa körs separat från huvudprogrammet

using Microsoft.VisualStudio.TestTools.UnitTesting;
using PragueParking.Core.Models;
using System.Linq;

namespace PragueParking.Tests
{
    [TestClass]  // Markerar att detta är en testklass
    public class ParkingTests
    {
        // Test 1: Kontrollera att vi kan parkera ett fordon
        [TestMethod]  // Markerar att detta är en testmetod
        public void ParkVehicle_ShouldReturnTrue_WhenSpaceAvailable()
        {
            // ARRANGE - Förbered testet
            var garage = new ParkingGarage(10);  // Skapa garage med 10 platser
            var car = new Car("ABC123");          // Skapa en bil

            // ACT - Utför handlingen vi testar
            var result = garage.ParkVehicle(car);

            // ASSERT - Kontrollera resultatet
            Assert.IsTrue(result);  // Parkeringen ska lyckas
            Assert.AreEqual(1, garage.GetTotalParkedVehicles());  // 1 fordon parkerat
        }

        // Test 2: Kontrollera att två motorcyklar får plats på samma plats
        [TestMethod]
        public void ParkingSpot_CanFitTwoMotorcycles()
        {
            // ARRANGE
            var spot = new ParkingSpot(1, 4);  // Plats med kapacitet 4
            var mc1 = new MC("MC001");         // Första MC (storlek 2)
            var mc2 = new MC("MC002");         // Andra MC (storlek 2)

            // ACT
            var result1 = spot.AddVehicle(mc1);
            var result2 = spot.AddVehicle(mc2);

            // ASSERT
            Assert.IsTrue(result1);                        // Första MC ska få plats
            Assert.IsTrue(result2);                        // Andra MC ska få plats
            Assert.AreEqual(2, spot.ParkedVehicles.Count); // 2 fordon på platsen
            Assert.AreEqual(0, spot.AvailableSpace);       // Ingen plats kvar (2+2=4)
        }

        // Test 3: Kontrollera att utcheckning tar bort fordonet
        [TestMethod]
        public void CheckOutVehicle_ShouldRemoveVehicle()
        {
            // ARRANGE
            var garage = new ParkingGarage(10);
            var car = new Car("XYZ789");
            garage.ParkVehicle(car);  // Parkera först

            // ACT
            var result = garage.CheckOutVehicle("XYZ789");

            // ASSERT
            Assert.IsTrue(result.success);  // Utcheckning ska lyckas
            Assert.AreEqual("XYZ789", result.vehicle.RegistrationNumber);
            Assert.AreEqual(0, garage.GetTotalParkedVehicles());  // Inga fordon kvar
        }

        // Test 4: Kontrollera att vi kan hitta ett parkerat fordon
        [TestMethod]
        public void FindVehicle_ShouldReturnCorrectSpot()
        {
            // ARRANGE
            var garage = new ParkingGarage(10);
            var car = new Car("FIND123");
            garage.ParkVehicle(car);

            // ACT
            var (found, spotNumber) = garage.FindVehicle("FIND123");

            // ASSERT
            Assert.IsTrue(found);  // Fordonet ska hittas
            Assert.IsTrue(spotNumber > 0 && spotNumber <= 10);  // Platsnummer ska vara giltigt
        }
    }
}
