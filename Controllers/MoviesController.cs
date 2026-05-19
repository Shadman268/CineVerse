using CineVerse.Data;
using CineVerse.Models.DTOs;
using CineVerse.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineVerse.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly CineVerseDbContext _context;

    public MoviesController(CineVerseDbContext context)
    {
        _context = context;
    }

    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
    {
        var movies = await _context.Movies
            .Where(m => m.IsActive)
            .Select(m => new MovieDto(
                m.Id,
                m.Title,
                m.Description,
                m.Genre,
                m.DurationMinutes,
                m.Language,
                m.ReleaseDate,
                m.PosterUrl,
                m.TrailerUrl,
                m.Rating,
                m.Director,
                m.Cast,
                m.IsActive
            ))
            .ToListAsync();

        return Ok(movies);
    }
    // will fix
    // GET: api/movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null || !movie.IsActive)
        {
            return NotFound();
        }

        var movieDto = new MovieDto(
            movie.Id,
            movie.Title,
            movie.Description,
            movie.Genre,
            movie.DurationMinutes,
            movie.Language,
            movie.ReleaseDate,
            movie.PosterUrl,
            movie.TrailerUrl,
            movie.Rating,
            movie.Director,
            movie.Cast,
            movie.IsActive
        );

        return Ok(movieDto);
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> CreateMovie(CreateMovieDto createMovieDto)
    {
        var movie = new Movie
        {
            Title = createMovieDto.Title,
            Description = createMovieDto.Description,
            Genre = createMovieDto.Genre,
            DurationMinutes = createMovieDto.DurationMinutes,
            Language = createMovieDto.Language,
            ReleaseDate = createMovieDto.ReleaseDate,
            PosterUrl = createMovieDto.PosterUrl,
            TrailerUrl = createMovieDto.TrailerUrl,
            Director = createMovieDto.Director,
            Cast = createMovieDto.Cast,
            IsActive = true
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        var movieDto = new MovieDto(
            movie.Id,
            movie.Title,
            movie.Description,
            movie.Genre,
            movie.DurationMinutes,
            movie.Language,
            movie.ReleaseDate,
            movie.PosterUrl,
            movie.TrailerUrl,
            movie.Rating,
            movie.Director,
            movie.Cast,
            movie.IsActive
        );

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movieDto);
    }

    // PUT: api/movies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMovie(int id, UpdateMovieDto updateMovieDto)
    {
        var movie = await _context.Movies.FindAsync(id);
        
        if (movie == null)
        {
            return NotFound();
        }

        // Update only provided fields
        if (!string.IsNullOrEmpty(updateMovieDto.Title))
            movie.Title = updateMovieDto.Title;
        
        if (!string.IsNullOrEmpty(updateMovieDto.Description))
            movie.Description = updateMovieDto.Description;
        
        if (!string.IsNullOrEmpty(updateMovieDto.Genre))
            movie.Genre = updateMovieDto.Genre;
        
        if (updateMovieDto.DurationMinutes.HasValue)
            movie.DurationMinutes = updateMovieDto.DurationMinutes.Value;
        
        if (!string.IsNullOrEmpty(updateMovieDto.Language))
            movie.Language = updateMovieDto.Language;
        
        if (updateMovieDto.ReleaseDate.HasValue)
            movie.ReleaseDate = updateMovieDto.ReleaseDate.Value;
        
        if (!string.IsNullOrEmpty(updateMovieDto.PosterUrl))
            movie.PosterUrl = updateMovieDto.PosterUrl;
        
        if (!string.IsNullOrEmpty(updateMovieDto.TrailerUrl))
            movie.TrailerUrl = updateMovieDto.TrailerUrl;
        
        if (updateMovieDto.Rating.HasValue)
            movie.Rating = updateMovieDto.Rating.Value;
        
        if (!string.IsNullOrEmpty(updateMovieDto.Director))
            movie.Director = updateMovieDto.Director;
        
        if (!string.IsNullOrEmpty(updateMovieDto.Cast))
            movie.Cast = updateMovieDto.Cast;
        
        if (updateMovieDto.IsActive.HasValue)
            movie.IsActive = updateMovieDto.IsActive.Value;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await MovieExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        
        if (movie == null)
        {
            return NotFound();
        }

        // Soft delete - just mark as inactive
        movie.IsActive = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> MovieExists(int id)
    {
        return await _context.Movies.AnyAsync(e => e.Id == id);
    }
}
