using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal static class BaseEntity
    {
        public static int ID { get; set; }

        public static void IDCheck(int id)
        {
            ID = id;
            for (int i = 0; i < ID; i++)
            {
                i = i + 1;
            }
        }


    }
}
