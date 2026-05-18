using System;
using System.Collections.Generic;
using System.Linq;
using PlacesApp.BLL.Interfaces;
using PlacesApp.BLL.DTO;
using PlacesApp.DAL.Interfaces;
using PlacesApp.DAL.Entities;

namespace PlacesApp.BLL.Services
{
    public class PlaceService : IPlaceService
    {
        private readonly IUnitOfWork _uow;

        public PlaceService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IEnumerable<PlaceDTO> GetAllPlaces()
        {
            return _uow.Places.GetAll().Select(p => new PlaceDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            });
        }

        public PlaceDTO GetPlace(int id)
        {
            var place = _uow.Places.Get(id);
            if (place == null) return null;
            return new PlaceDTO { Id = place.Id, Name = place.Name, Description = place.Description };
        }

        public void CreatePlace(PlaceDTO placeDto)
        {
            var place = new Place { Name = placeDto.Name, Description = placeDto.Description };
            _uow.Places.Create(place);
            _uow.Save();
        }

        public void UpdatePlace(PlaceDTO placeDto)
        {
            var place = _uow.Places.Get(placeDto.Id);
            if (place != null)
            {
                place.Name = placeDto.Name;
                place.Description = placeDto.Description;
                _uow.Places.Update(place);
                _uow.Save();
            }
        }

        public void DeletePlace(int id)
        {
            _uow.Places.Delete(id);
            _uow.Save();
        }

        public void AddQuestion(QuestionDTO questionDto)
        {
            var user = _uow.Users.Get(questionDto.UserId);
            if (user == null || user.Role != "Manager")
            {
                throw new UnauthorizedAccessException("Тільки менеджер може додавати запитання.");
            }

            var question = new PlaceQuestion
            {
                PlaceId = questionDto.PlaceId,
                QuestionText = questionDto.QuestionText,
                UserId = questionDto.UserId
            };

            _uow.Questions.Create(question);
            _uow.Save();
        }
    }
}