using CrudOperation.Data;
using CrudOperation.Models;
using Microsoft.AspNetCore.Mvc;

public class CourseController : Controller
{
    private readonly ApplicationDbContext _context;

    public CourseController(ApplicationDbContext context)
    {
        _context = context;
    }

    // INDEX → ONLY LOAD VIEW
    public IActionResult Index()
    {
        return View();
    }

    // AJAX DATA LOAD
    [HttpGet]
    public IActionResult GetAll(string search = "")
    {
        var data = _context.Courses
            .Where(x => string.IsNullOrEmpty(search) || x.CourseName.Contains(search))
            .ToList();

        return Json(data);
    }

    // CREATE VIEW
    public IActionResult Create()
    {
        return View();
    }

    // AJAX CREATE
    [HttpPost]
    public IActionResult Create(Course course)
    {
        if (!ModelState.IsValid)
            return Json(false);

        _context.Courses.Add(course);
        _context.SaveChanges();

        return Json(true);
    }

    // EDIT VIEW
    public IActionResult Edit(int id)
    {
        var course = _context.Courses.Find(id);
        if (course == null) return NotFound();
        return View(course);
    }

    // AJAX UPDATE
    [HttpPost]
    public IActionResult Edit(Course course)
    {
        _context.Courses.Update(course);
        _context.SaveChanges();
        return Json(true);
    }

    // DELETE VIEW
    public IActionResult Delete(int id)
    {
        var course = _context.Courses.Find(id);
        if (course == null) return NotFound();
        return View(course);
    }

    // AJAX DELETE
    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        var course = _context.Courses.Find(id);
        _context.Courses.Remove(course);
        _context.SaveChanges();
        return Json(true);
    }
}
