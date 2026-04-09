namespace Ben10OmnitrixApp.Models
{
    // The Model represents the structure of our data.
    public class Alien
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string PrimaryPower { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}