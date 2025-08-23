namespace UniversityManagement.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student()
            {
                Name = "Test",
            };
            Student student2 = new Student()
            {
                Name = "Kagiz"
            };

            Console.WriteLine(student.Name);
            Console.WriteLine(student2.Name);
            Console.WriteLine();

            Teacher teacher = new Teacher()
            {
                Name = "Revan",
                Subject = Subject.Geography
            };

            Console.WriteLine(teacher.Name);
            Console.WriteLine(teacher.Subject);
            Console.WriteLine();

            Exam exam = new Exam()
            {
                StartDate = DateTime.Now,
                DurationInMinutes = 20,
                
            };


            Group group = new Group()
            {
                Name = "PB306",
                ID = student.ID,

            };

            Group group1 = new Group()
            {
                Name = "PB307",
                ID = student2.ID,
            };


            Console.WriteLine(group.Name);
            Console.WriteLine(group.ID);
            Console.WriteLine(group1.Name);
            Console.WriteLine(group1.ID);


        }
    }
}
