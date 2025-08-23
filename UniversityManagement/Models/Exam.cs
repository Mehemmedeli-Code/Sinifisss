using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal class Exam
    {
        public string Subject { get; set; }
        public string Teacher { get; set; }
        public DateTime StartDate { get; set; }
        public int DurationInMinutes { get; set; }
        public DateTime EndDate { get; set; }

        public Dictionary<Student, int> grades { get; set; }











        public int AddGrade(Student student, int grade)
        {
            grades.Add(student, grade);
            return grade;
        }






        public int UpdateGrade(Student student, int grade)
        {
            if (!grades.ContainsKey(student))
            {
                grades.Add(student, grade);
                Console.WriteLine($"{student.Name} bali {grade} qeder artdi");
                return grade;
            }
            return grades[student];
        }




    }
}



