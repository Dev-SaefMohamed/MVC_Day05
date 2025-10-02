using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace MvcPracticeDay02.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        // relationships
        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
