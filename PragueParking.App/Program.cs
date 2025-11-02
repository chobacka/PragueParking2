// Programmets ingångspunkt (Main-metoden)
// Detta är första koden som körs när programmet startas

using PragueParking.App.UI;

namespace PragueParking.App
{
    class Program
    {
        static void Main(string[] args)
        {
            // Skapa UI-objektet
            var ui = new ConsoleUI();

            // Starta huvudloopen
            ui.Run();
        }
    }
}
