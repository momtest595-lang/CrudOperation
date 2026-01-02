using System.ComponentModel.DataAnnotations.Schema;

namespace CrudOperation.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
        public string? ImagePaths {  get; set; }
        [NotMapped]
        public List<IFormFile>?  Images { get; set; }
        [NotMapped]
        public List<string>? RemoveImages { get; set; }
    }
}
