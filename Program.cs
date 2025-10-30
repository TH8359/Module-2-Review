using System;

namespace Module_2_Review
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            Student studentOne = new Student() { Name = "George", ID = 1 };
            Student studentTwo = new Student() { Name = "John", ID = 2 };
            Student studentThree = new Student() { Name = "Thomas", ID = 3 };
            Student studentFour = new Student() { Name = "James", ID = 4 };
            
            students.Add(studentOne);
            students.Add(studentTwo);
            students.Add(studentThree);
            students.Add(studentFour);
        }
    }
}