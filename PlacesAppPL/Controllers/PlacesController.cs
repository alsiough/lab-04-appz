using Microsoft.AspNetCore.Mvc;
using PlacesApp.BLL.DTO;
using PlacesApp.BLL.Interfaces;
using PlacesApp.PL.Models;
using System;
using System.Runtime.InteropServices;

namespace PlacesApp.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlacesController : ControllerBase
    {
        private readonly IPlaceService _placeService;

        public PlacesController(IPlaceService placeService)
        {
            _placeService = placeService;
        }

        // GET: api/places
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_placeService.GetAllPlaces());
        }

        // GET: api/places/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var place = _placeService.GetPlace(id);
            if (place == null) return NotFound();
            return Ok(place);
        }

        // POST: api/places
        [HttpPost]
        public IActionResult Create([FromBody] CreatePlaceRequest request)
        {
            var dto = new PlaceDTO { Name = request.Name, Description = request.Description };
            _placeService.CreatePlace(dto);
            return StatusCode(201);
        }

        // PUT: api/places/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreatePlaceRequest request)
        {
            var dto = new PlaceDTO { Id = id, Name = request.Name, Description = request.Description };
            _placeService.UpdatePlace(dto);
            return NoContent(); // 204 No Content
        }

        // DELETE: api/places/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _placeService.DeletePlace(id);
            return NoContent();
        }

        // POST: api/places/5/questions
        [HttpPost("{id}/questions")]
        public IActionResult AddQuestion(int id, [FromBody] CreateQuestionRequest request)
        {
            try
            {
                var dto = new QuestionDTO
                {
                    PlaceId = id,
                    QuestionText = request.QuestionText,
                    UserId = request.UserId
                };

                _placeService.AddQuestion(dto);
                return Ok(new { message = "Запитання успішно додано." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { error = ex.Message });
            }
        }
    }
}