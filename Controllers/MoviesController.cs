using Microsoft.AspNetCore.Mvc;
using MovieApiAssignment4.Dtos;
using MovieApiAssignment4.Models;
using MovieApiAssignment4.Repositories;

namespace MovieApiAssignment4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _repository;

        public MoviesController(IMovieRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<object>> GetAllMovies(int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1)
                pageSize = 5;

            var totalRecords = await _repository.GetTotalCountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            var movies = await _repository.GetAllAsync(pageNumber, pageSize);

            var movieDtos = movies.Select(m => new MovieReadDto
            {
                Id = m.Id,
                Title = m.Title,
                ReleaseYear = m.ReleaseYear,
                Genre = m.Genre,
                ImgUrl = m.ImgUrl
            });

            var response = new
            {
                pageNumber,
                pageSize,
                totalRecords,
                totalPages,
                data = movieDtos
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieReadDto>> GetMovieById(int id)
        {
            var movie = await _repository.GetByIdAsync(id);

            if (movie == null)
                return NotFound();

            var movieDto = new MovieReadDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                ImgUrl = movie.ImgUrl
            };

            return Ok(movieDto);
        }

        [HttpPost]
        public async Task<ActionResult<MovieReadDto>> CreateMovie(MovieCreateDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = new Movie
            {
                Title = createDto.Title,
                ReleaseYear = createDto.ReleaseYear,
                Genre = createDto.Genre,
                ImgUrl = createDto.ImgUrl
            };

            var createdMovie = await _repository.AddAsync(movie);

            var readDto = new MovieReadDto
            {
                Id = createdMovie.Id,
                Title = createdMovie.Title,
                ReleaseYear = createdMovie.ReleaseYear,
                Genre = createdMovie.Genre,
                ImgUrl = createdMovie.ImgUrl
            };

            return CreatedAtAction(nameof(GetMovieById), new { id = createdMovie.Id }, readDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateMovie(int id, MovieUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var movie = new Movie
            {
                Id = id,
                Title = updateDto.Title,
                ReleaseYear = updateDto.ReleaseYear,
                Genre = updateDto.Genre,
                ImgUrl = updateDto.ImgUrl
            };

            var updated = await _repository.UpdateAsync(movie);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMovie(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}