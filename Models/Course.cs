using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace MvcPracticeDay02.Models
{
    public class Course
    {
        public int Id { get; set; }

        
        public string Name { get; set; }

        public int Degree { get; set; }

        public int MinDegree { get; set; }

        //relationships
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<StuCrsRes> StuCrsRes { get; set; }

    }
}
