using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal class Teacher:BaseEntity
    {
        public string Name { get; set; }

        public Subject Subject { get; set; }
    }
}
