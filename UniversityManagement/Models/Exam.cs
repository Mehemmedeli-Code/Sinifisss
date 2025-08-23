using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal class Exam:BaseEntity
    {
        public string Subject { get; set; }
        public string Teacher { get; set; }
        public DateTime StartDate { get; set; }= DateTime.Now;
        public int DurationInMinutes { get; set; }
        public DateTime EndDate { get { return StartDate.AddMinutes(DurationInMinutes); } }

        public Dictionary<Student, int> grades { get; set; }



        public void AddGrade(Student student, int grade)
        {
            grades.Add(student, grade);
            
        }






        public void UpdateGrade(Student student, int grade)
        {
            if (!grades.ContainsKey(student))
            {
                grades.Add(student, grade);
            }
        }
    }
}



