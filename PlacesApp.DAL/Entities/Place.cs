namespace PlacesApp.DAL.Entities
{
    public class Place
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<PlaceQuestion> Questions { get; set; } = new List<PlaceQuestion>();
    }
}