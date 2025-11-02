// Abstrakt basklass för alla fordonstyper
// Den definierar gemensamma egenskaper och beteenden som alla fordon har

using System;

namespace PragueParking.Core.Models
{
    public abstract class Vehicle
    {
        // Registreringsnummer för fordonet (t.ex. "ABC123")
        public string RegistrationNumber { get; set; }

        // Tiden när fordonet parkerades
        public DateTime CheckInTime { get; set; }

        // Abstrakt property - varje fordonstyp måste definiera sin egen storlek
        // Bil = 4, MC = 2
        public abstract int Size { get; }

        // Abstrakt property - varje fordonstyp måste definiera sin typ
        public abstract VehicleType Type { get; }

        // Konstruktor som körs när ett nytt fordon skapas
        protected Vehicle(string registrationNumber)
        {
            // Sparar registreringsnumret i versaler (stora bokstäver) för enhetlighet
            RegistrationNumber = registrationNumber.ToUpper();
            // Sätter incheckningstiden till nu
            CheckInTime = DateTime.Now;
        }

        // Beräknar hur länge fordonet har stått parkerat
        public TimeSpan GetParkedDuration()
        {
            return DateTime.Now - CheckInTime;
        }

        // Returnerar en snygg strängrepresentation av fordonet
        public override string ToString()
        {
            return $"{Type}: {RegistrationNumber}";
        }
    }
}