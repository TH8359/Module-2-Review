namespace Module_2_Review;

public class Student
{
    public string Name { get; set; }
    public int ID { get; set; }
    public static List<double> Grades = new List<double>() {};

    
    
    static void AddGrade(double grade)
    {
        Grades.Add(grade);
    }

    static void AddGrade(params double[] grades)
    {
        Grades.AddRange(grades);
    }
    
}



