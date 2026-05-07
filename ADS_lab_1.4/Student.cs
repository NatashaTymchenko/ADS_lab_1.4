using System;

namespace SortingLab
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int Group { get; set; }
        public string Faculty { get; set; }

        public Student(string lastName, string firstName, int group, string faculty)
        {
            LastName = lastName;
            FirstName = firstName;
            Group = group;
            Faculty = faculty;
        }

        public override string ToString()
        {
            return string.Format("{0,-10} | {1,-15} | {2,-15} | {3,-15}", Group, LastName, FirstName, Faculty);
        }
    }
}