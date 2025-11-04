namespace BlogBackend.Models
{
    public class Post
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        // 👇 Lägg till denna rad
        public string Author { get; set; } = "Okänd";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
