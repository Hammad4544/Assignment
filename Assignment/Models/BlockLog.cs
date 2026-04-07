namespace Assignment.Models
{
    public class BlockLog
    {
        public string Ip { get; set; } = null;
        public string CountryCode { get; set; } = null;
        public bool IsBlocked { get; set; }
        public DateTime Time { get; set; }
        public string UserAgent { get; set; } = null;
    }
}
