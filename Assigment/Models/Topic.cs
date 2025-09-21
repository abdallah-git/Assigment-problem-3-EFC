using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Models
{
    internal class Topic
    {

        [Key]
        public int Id { get; set; } 



        public string Name { get; set; }


        public List<Course> Courses { get; set; } 







    }
}
