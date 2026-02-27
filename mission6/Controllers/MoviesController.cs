using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mission6.Data;
using mission6.Models;

namespace mission6.Controllers;

public class MoviesController : Controller
{
    private readonly MovieCollectionContext _context;

    public MoviesController(MovieCollectionContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult AddMovie()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult AddMovie(Movie movie)
    {
        ModelState.Remove("Category");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }

        _context.Movies.Add(movie);
        _context.SaveChanges();

        return View("Confirmation", movie);
    }

    [HttpGet]
    public IActionResult DisplayMovies()
    {
        var listOfMovies = _context.Movies.Include(m => m.Category).ToList();
        return View(listOfMovies);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null) return NotFound();

        ViewBag.Categories = _context.Categories.ToList();
        return View(movie);
    }

    [HttpPost]
    public IActionResult Edit(Movie movie)
    {
        ModelState.Remove("Category");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }

        var existingMovie = _context.Movies.Find(movie.MovieId);
        if (existingMovie == null) return NotFound();

        existingMovie.Title = movie.Title;
        existingMovie.Year = movie.Year;
        existingMovie.CategoryId = movie.CategoryId;
        existingMovie.Director = movie.Director;
        existingMovie.Rating = movie.Rating;
        existingMovie.Edited = movie.Edited;
        existingMovie.CopiedToPlex = movie.CopiedToPlex;
        existingMovie.LentTo = movie.LentTo;
        existingMovie.Notes = movie.Notes;

        _context.SaveChanges();

        return RedirectToAction("DisplayMovies");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
        }

        return RedirectToAction("DisplayMovies");
    }
}