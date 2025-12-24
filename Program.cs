using QuranTracker.Services;
using QuranTracker.Models;

var tracker = new QuranTrackerService();
tracker.Load();

Console.WriteLine("Quran Page Review Tracker");
Console.WriteLine("-------------");
Console.Write("Commands: list | review <page>, exit");

while (true)
{

    Console.Write("> ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    var parts = input.Split(" ");
    var command = parts[0].ToLower();

    if (command == "exit")
    {
        tracker.Save();
        break;
    }

    if (command == "list")
    {
        foreach (var page in tracker.QuranPages)
        {
            var days = page.DaysSinceLastReviewed();
            var status = days < 0 ? "Never" : $"{days} days ago";

            Console.WriteLine($"Page {page.PageNumber} (Surah {page.SurahName}): Last reviewed: {status}");
        }
    }

    if (command == "review" && parts.Length == 2)
    {
        if (int.TryParse(parts[1], out int pageNumber))
        {
            var page = tracker.GetPage(pageNumber);
            if (page != null)
            {
                page.LastReviewed = DateTime.Now;
                tracker.Save();
                Console.WriteLine($"Page {pageNumber} marked as reviewed today.");
            }
            else
            {
                Console.WriteLine($"Page {pageNumber} not found.");
            }
        }
    }
        
    
}