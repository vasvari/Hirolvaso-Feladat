namespace Hirolvaso.Models
{
    public class Kep
    {
        public const string URL_BASE = "https://www.bing.com";
        public const string DESKTOP_RESOLUTION = "_1920x1080.jpg";
        public const string MOBILE_RESOLUTION = "_720x1280.jpg";

        public required string UrlBase { get; set; }
        public required string Copyright { get; set; }
        public required string Quiz { get; set; }
    }

    public class Hatterkep
    {
        public List<Kep> Images { get; set; } = [];
    }
}
