using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Models
{
    internal class University
    {
        public string Name { get; set; }

        public List<Group> groups { get; set; }

        public List<Teacher> teachers { get; set; }


        public void AddGroup(Group group)
        {
            groups.Add(group);
        }
        public void RemoveGroup(Group group)
        {
            groups.Remove(group);
        }
        public void AddTeacher(Teacher teacher)
        {
            teachers.Add(teacher);
        }
        public void RemoveTeacher(Teacher teacher)
        {
            teachers.Remove(teacher);
        }

        public void PrintAllGroups()
        {
            foreach (Group group in groups)
            {
                Console.WriteLine($"{group}");
            }
        }

        public void GroupsLongerThan(int years)
        {
            foreach(Group group in groups)
            {
                if(group.EndDate.Year > years)
                {
                    Console.WriteLine(group.Name);
                }
            }
        }
    }
}
