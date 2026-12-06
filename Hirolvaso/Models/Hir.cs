namespace Hirolvaso.Models
{
    public class Blog
    {
        public Hir[] Items { get; set; } = [];
    }

    public class Hir
    {
        public required string Title { get; set; }
        public required string pubDate { get; set; }
        public required string Link { get; set; }
        public required string Description { get; set; }
        public Enclosure? Enclosure { get; set; }
    }

    public class Enclosure
    {
        public required string Link { get; set; }
    }


}
