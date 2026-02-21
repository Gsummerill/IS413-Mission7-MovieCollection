using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission06_Summerill.Models;

namespace Mission06_Summerill.Controllers;

public class MoviesController : Controller
{
    private readonly MovieDbContext _context;

    public MoviesController(MovieDbContext context)
    {
        _context = context;
    }

    // GET: /Movies
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .OrderBy(m => m.Title)
            .ToListAsync();

        return View(movies);
    }

    // GET: /Movies/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: /Movies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.MovieId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        _context.Update(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: /Movies/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: /Movies/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movieToDelete = await _context.Movies.FindAsync(id);
        if (movieToDelete == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movieToDelete);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}