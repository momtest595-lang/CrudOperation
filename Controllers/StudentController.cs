using CrudOperation.Data;
using CrudOperation.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudOperation.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public StudentController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index(string searchText)
        {

            var students = _context.Students.AsQueryable();
            if(!string.IsNullOrWhiteSpace(searchText))
            {
                students = students.Where(s => s.Name.Contains(searchText) || s.City.Contains(searchText));
            }
            ViewBag.SearchText = searchText;
            return View(students.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            List<string> imageNames = new();

            if (student.Images != null && student.Images.Count > 0)
            {
                foreach (var image in student.Images)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    string path = Path.Combine(_env.WebRootPath, "images", fileName);

                    using var stream = new FileStream(path, FileMode.Create);
                    image.CopyTo(stream);

                    imageNames.Add(fileName);
                }
            }

            student.ImagePaths = string.Join(",", imageNames);

            _context.Students.Add(student);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound();

            return View(student);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);

            var existingStudent = _context.Students.Find(student.Id);
            if (existingStudent == null)
                return NotFound();

            // Update fields
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.City = student.City;

            var existingImages = existingStudent.ImagePaths?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .ToList() ?? new List<string>();

            if (student.RemoveImages != null && student.RemoveImages.Any())
            {
                foreach (var img in student.RemoveImages)
                {
                    if (existingImages.Contains(img))
                    {
                        string imgPath = Path.Combine(_env.WebRootPath, "images", img);
                        if (System.IO.File.Exists(imgPath))
                            System.IO.File.Delete(imgPath);

                        existingImages.Remove(img);
                    }
                }
            }
            if (student.Images != null && student.Images.Count > 0)
            {
                foreach (var image in student.Images)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
                    string path = Path.Combine(_env.WebRootPath, "images", fileName);

                    using var stream = new FileStream(path, FileMode.Create);
                    image.CopyTo(stream);

                    existingImages.Add(fileName);
                }
            }

            existingStudent.ImagePaths = string.Join(",", existingImages);

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                if (!string.IsNullOrEmpty(student.ImagePaths))
                {
                    foreach (var img in student.ImagePaths.Split(','))
                    {
                        string path = Path.Combine(_env.WebRootPath, "images", img);
                        if (System.IO.File.Exists(path))
                            System.IO.File.Delete(path);
                    }
                }

                _context.Students.Remove(student);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
