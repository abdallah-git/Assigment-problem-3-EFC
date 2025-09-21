using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Models
{
    internal class Course
    {



        public int Id { get; set; } 

        public string Nmae { get; set; } 


        public int Duration { get; set; }


        public string Description { get; set; }


        [ForeignKey(nameof(Topic))]
        public int TopicId { get; set; }

        public Topic Topic { get; set; }


        public List<Studcourse> studcoursess { get; set; }



        public List<CourseINS> cs { get; set; } 









    }
}
