namespace QuranTracker.Models
{
    public class QuranPage
    {
        public int PageNumber { get; set; }
        public string SurahName { get; set; } = "";
        public DateTime? LastReviewed { get; set; }

        public int DaysSinceLastReviewed()
        {
            if (LastReviewed == null)
                return -1;

            return (DateTime.Now - LastReviewed.Value).Days;
        }
    }
}