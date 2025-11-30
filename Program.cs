using System;
using System.Collections.Generic;

namespace Module_2_Review
{
    class Program
    {

        public static void Main(string[] args)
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

            Student.AddGrade(studentOne, 50.5);
            Student.AddGrade(studentOne, 70.5, 50.5);

            Student.AddGrade(studentTwo, 80.5);
            Student.AddGrade(studentTwo, 90.5, 60.8);

            Student.AddGrade(studentThree, 95.2);
            Student.AddGrade(studentThree, 80.9, 65.7);

            Student.AddGrade(studentFour, 65.5);
            Student.AddGrade(studentFour, 56.6, 74.4);

             

    foreach (Student student in students)
            {
                Console.WriteLine($"STUDENT ID: {student.ID}");
                Console.WriteLine($"STUDENT NAME: {student.Name}");
                foreach (double grade in student.Grades)
                {
                    Console.WriteLine($"STUDENT GRADE: {grade}");
                }
                Console.WriteLine($"STUDENT AVERAGE GRADE: {Student.CalculateAverageGrade(student)}");
            }
        }

        
        
    }
    
}