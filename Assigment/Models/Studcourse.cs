using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Models
{
    [PrimaryKey(nameof(StudentId), nameof(CourseId))]
    internal class Studcourse
    {


        [ForeignKey(nameof(student))]
        public int StudentId { get; set; } 
        public Student student { get; set; }
        public int Grade { get; set; }



        [ForeignKey(nameof(course))]
        public int CourseId { get; set; }
        public Course course { get; set; } 





    }
}
