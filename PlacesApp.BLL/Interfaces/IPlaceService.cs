using System.Collections.Generic;
using PlacesApp.BLL.DTO;

namespace PlacesApp.BLL.Interfaces
{
    public interface IPlaceService
    {
        IEnumerable<PlaceDTO> GetAllPlaces();
        PlaceDTO GetPlace(int id);
        void CreatePlace(PlaceDTO placeDto);
        void UpdatePlace(PlaceDTO placeDto);
        void DeletePlace(int id);
        void AddQuestion(QuestionDTO questionDto);
    }
}