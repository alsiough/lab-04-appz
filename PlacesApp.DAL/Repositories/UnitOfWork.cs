using PlacesApp.DAL.Interfaces;
using PlacesApp.DAL.Context;
using PlacesApp.DAL.Entities;

namespace PlacesApp.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PlacesDbContext _context;
        private IRepository<Place> _placeRepository;
        private IRepository<PlaceQuestion> _questionRepository;
        private IRepository<User> _userRepository;

        public UnitOfWork(PlacesDbContext context)
        {
            _context = context;

            _context.Database.EnsureCreated();
            if (!_context.Users.Any())
            {
                _context.Users.Add(new User { Id = 1, Username = "Admin", Role = "Manager" });
                _context.Users.Add(new User { Id = 2, Username = "Guest", Role = "User" });
                _context.SaveChanges();
            }
        }

        public IRepository<Place> Places => _placeRepository ??= new Repository<Place>(_context);
        public IRepository<PlaceQuestion> Questions => _questionRepository ??= new Repository<PlaceQuestion>(_context);
        public IRepository<User> Users => _userRepository ??= new Repository<User>(_context);

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}