using System;
using System.Threading.Tasks;
using WorldCupData;

namespace WorldCupApp
{
    class TestGERMatches
    {
        static async Task Main(string[] args)
        {
            try
            {
                Console.WriteLine("Dohvatanje utakmica za Nemačku (GER)...");
                Console.WriteLine("==========================================");
                
                using (var manager = new WorldCupDataManager())
                {
                    // Dohvati utakmice za muškarce
                    Console.WriteLine("\n--- MUŠKARCI ---");
                    var menMatches = await manager.GetMatchesByCountryAsync("men", "GER");
                    if (menMatches != null && menMatches.Count > 0)
                    {
                        foreach (var match in menMatches)
                        {
                            Console.WriteLine($"Datum: {match.Date}");
                            Console.WriteLine($"Domaćin: {match.Home_Team?.Country} vs Gost: {match.Away_Team?.Country}");
                            Console.WriteLine($"Rezultat: {match.Home_Team?.Goals_For} - {match.Away_Team?.Goals_For}");
                            Console.WriteLine($"Status: {match.Status}");
                            Console.WriteLine("---");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Nema utakmica za muškarce.");
                    }

                    // Dohvati utakmice za žene
                    Console.WriteLine("\n--- ŽENE ---");
                    var womenMatches = await manager.GetMatchesByCountryAsync("women", "GER");
                    if (womenMatches != null && womenMatches.Count > 0)
                    {
                        foreach (var match in womenMatches)
                        {
                            Console.WriteLine($"Datum: {match.Date}");
                            Console.WriteLine($"Domaćin: {match.Home_Team?.Country} vs Gost: {match.Away_Team?.Country}");
                            Console.WriteLine($"Rezultat: {match.Home_Team?.Goals_For} - {match.Away_Team?.Goals_For}");
                            Console.WriteLine($"Status: {match.Status}");
                            Console.WriteLine("---");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Nema utakmica za žene.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greška: {ex.Message}");
            }
            
            Console.WriteLine("\nPritisnite Enter za izlaz...");
            Console.ReadLine();
        }
    }
}
