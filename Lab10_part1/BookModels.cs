namespace Lab10_part1
{
    internal class BookCata
    {
        public string cataTitle { get; set; } = string.Empty;
        public int cata { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int quant { get; set; }
        public string info { get; set; } = string.Empty;
    }
}