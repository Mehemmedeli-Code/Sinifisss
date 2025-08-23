using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal class BaseEntity
    {
        public int ID { get; set; } = 0;

        public static int Count { get; set; } = 0;

        public void Baseentity()
        {
            ID = ++Count;
        }


    }
}
