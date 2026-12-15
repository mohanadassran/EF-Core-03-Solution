using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_03.Models
{
    public class Categories
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }

        public Categories? ParentCategory { get; set; }

        public ICollection<Categories> SubCategories { get; set; }= new HashSet<Categories>();

        public ICollection<Courses> Courses { get; set; } = new HashSet<Courses  >();
    }
}
