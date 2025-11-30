namespace Module_2_Review;

public class Student
{

    public string Name { get; set; }
    public  int ID { get; set; }
    public  List<double> Grades = new List<double>();
    
    
     

    public static void AddGrade(Student student, double grade)
    {
        student.Grades.Add(grade);
        
        
    }

    public static void AddGrade(Student student, params double[] grades)
    {
        student.Grades.AddRange(grades);
        
        
    }

    

    public static double CalculateAverageGrade(Student student)
    {
        double result = 0;

        if (student.Grades.Count > 0)
        {
            foreach (double number in student.Grades)
            {
                result += number;
            }

            result /= student.Grades.Count;
        }
        
        return result;
    }

    
}





