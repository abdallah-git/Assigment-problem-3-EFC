using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Models
{
    internal class Instructor
    {

        public int Id { get; set; }



        public string Name { get; set; }



        public string Address { get; set; }



        public int Salary { get; set; }

        [NotMapped] 
        public int Bouns { get; set; }



        public int Hourrate { get; set; }


        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }


        [InverseProperty(nameof(Department.instructors))]

        public Department Department { get; set; }




        [InverseProperty(nameof(Department.Instructormanage))]
        public Department Departmentmanage { get; set; }





        public List<CourseINS> courseINs { get; set; } 




    }
}
