using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MvcPracticeDay02.Models
{
    public class Department
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string? MgrName { get; set; }

        // relationships
        public ICollection<Student> Students { get; set; }
        public ICollection<Teacher> Teachers { get; set; }
    }
}
