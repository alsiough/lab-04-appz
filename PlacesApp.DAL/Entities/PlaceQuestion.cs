namespace PlacesApp.DAL.Entities
{
    public class PlaceQuestion
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public int PlaceId { get; set; }
        public int UserId { get; set; }
    }
}