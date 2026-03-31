using System.Diagnostics;


class CacheDemo
{
    // "RAM" storage
    private static Dictionary<string, string> _ramCache = new Dictionary<string, string>();

    static void Main()
    {
        Console.WriteLine("=== ⚡ RAM CACHING BENCHMARK ⚡ ===");

        while (true)
        {
            Console.Write("\nEnter a Keyword to search (or 'exit'): ");
            string input = Console.ReadLine()?.ToLower();
            if (input == "exit") break;

            Stopwatch timer = Stopwatch.StartNew();

            if (_ramCache.ContainsKey(input))
            {
                // CASE 1: Data is in RAM
                string data = _ramCache[input];
                timer.Stop();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[⚡ CACHE HIT] Found in RAM instantly!");
                Console.WriteLine($"Result: {data}");
                Console.WriteLine($"Time Elapsed: {timer.Elapsed.TotalMilliseconds} ms");
            }
            else
            {
                // CASE 2: Data is NOT in RAM (Simulating a slow Database/Disk)
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[🐌 CACHE MISS] Fetching from 'Slow Disk'...");

                string simulatedData = SimulateSlowDatabase(input);

                // Save to RAM for next time!
                _ramCache[input] = simulatedData;

                timer.Stop();
                Console.WriteLine($"Done! Data saved to RAM.");
                Console.WriteLine($"Time Elapsed: {timer.Elapsed.TotalMilliseconds} ms");
            }

            Console.ResetColor();
        }
    }

    static string SimulateSlowDatabase(string key)
    {
        // We force the program to wait 2 seconds to act like a slow hard drive
        Thread.Sleep(2000);
        return $"Data Entry for '{key.ToUpper()}' - Verified at {DateTime.Now:HH:mm:ss}";
    }
}