using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_03.Models
{
    public class Courses
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public CourseLevel Level { get; set; }

        public bool IsPublished { get; set; }

        public DateTime? PublishedDate { get; set; }

        public int InstructorId { get; set; }

        public Instructors Instructor { get; set; } = null!;

        public int CategoryId { get; set; }

        public Categories Category { get; set; } = null!;

        public ICollection<Enrollments> Enrollments { get; set; }= new HashSet<Enrollments>();
    }
}
