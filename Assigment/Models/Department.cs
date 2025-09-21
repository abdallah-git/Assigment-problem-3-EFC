using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Models
{
    internal class Department
    {
        public int Id { get; set; }



        public string Name { get; set; }


        public DateOnly Hiringdate { get; set; }


        public ICollection<Student> students { get; set; } = new HashSet<Student>();


        [InverseProperty(nameof(Instructor.Department))]
        public ICollection<Instructor> instructors { get; set; } = new HashSet<Instructor>();



        [ForeignKey(nameof(Instructormanage))]
        public int InstructorId { get; set; }



        [InverseProperty(nameof(Instructor.Departmentmanage))]
        public Instructor Instructormanage { get; set; }









    }
}
