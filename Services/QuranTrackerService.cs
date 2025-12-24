using System.Text.Json;
using QuranTrackerApp.Models;

namespace QuranTracker.Models
{
    public class QuranTrackerService
    {
        private const string DataFilePath = "Data/pages.json";
        public List<QuranPage> QuranPages { get; private set; } = new();

        public void Load()
        {
            if (!File.Exists(DataFilePath))
            {
                QuranPages = new List<QuranPage>();
                return;
            }
            var jsonData = File.ReadAllText(DataFilePath);
            QuranPages = JsonSerializer.Deserialize<List<QuranPage>>(jsonData) ?? new List<QuranPage>();
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(Pages, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DataFilePath, json);
        }

        public QuranPage? GetPage(int pageNumber)
        {
            return QuranPages.FirstOrDefault(p => p.PageNumber == pageNumber);
        }
    }
}