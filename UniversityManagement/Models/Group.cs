using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal class Group:BaseEntity
    {

        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public int DurationInYears { get; set; }
        public DateTime EndDate { get; set; }

        public List<Student> Students { get; set; }

        public List<Exam> exams { get; set; }




        public void AddStudent(Student student)
        {
            Students.Add(student);
        }

        public void RemoveStudent(Student student)
        {
            Students.Remove(student);
        }

        public void AddExam(Exam exam)
        {
            exams.Add(exam);
        }

        public void RemoveExam(Exam exam)
        {
            exams.Remove(exam);
        }

        public void PrintExamResults()
        {
            Console.WriteLine($"{Students}adli sagirdlerin {exams} qiymetleri");
        }
    }
}
