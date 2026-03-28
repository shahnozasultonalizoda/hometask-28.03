using System.Xml.Linq;

namespace Hometask1;

public class Student : Person
{
    private int numCourses = 0;
    private string[] courses = new string[10];
    private int[] grades = new int[10];

    //ili
    // List<string> courses = new List<string>();
    // List<int> grades = new List<int>();

    public Student(string name, string address) : base(name, address)
    {
    }



    // public void AddCourseGrade(string course , int grade)
    // {
    //     courses.Add(course);
    //     grades.Add(grade);
    // }


    //ili

    public void AddCourseGrade(string course, int grade)
    {
        if (numCourses < courses.Length)
        {
            courses[numCourses] = course;
            grades[numCourses] = grade;
            numCourses++;
        }
        else
        {
            Console.WriteLine("Массив заполнен!");
        }
    }

    public void PrintGrades()
    {
        for (int i = 0; i < numCourses; i++)
        {
            System.Console.WriteLine($"Course : {courses[i]}  , Grade : {grades[i]}");
        }
    }

    public double GetAverageGrade()
    {
        if (numCourses == 0)
        {
            return 0;
        }
        int sum = 0;
        for(int i=0; i< numCourses; i++)
        {
            sum+=grades[i];
        }
        return sum/numCourses;
    }

    //ili

    // public double GetAverageGrade()
    // {
    //    return grades.Average();
    // }

public override string ToString()
    {
        return $"Student :  {base.ToString()}";
    }



}
