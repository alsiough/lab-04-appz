using PlacesApp.DAL.Entities;

namespace PlacesApp.DAL.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Place> Places { get; }
        IRepository<PlaceQuestion> Questions { get; }
        IRepository<User> Users { get; }
        void Save();
    }
}