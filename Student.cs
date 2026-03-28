namespace Task1;

public class Student : Person
{
    private int _numCourses = 0;
    private List<string> _courses = new List<string>();
    private List<int> _grades = new List<int>();

    public Student(string Name, string Address, int NumCourses) : base(Name, Address)
    {
        _numCourses = NumCourses;
    }


    public void AddCourseGrade(string Course, int Grade)
    {
        _courses.Add(Course);
        _grades.Add(Grade);
    }

    public void PrintGrades()
    {

        foreach (var item in _grades)
        {
            Console.WriteLine(item);
        }
    }

    public double GetAverage()
    {

        double sum = 0;
        foreach (var item in _grades)
        {
            sum += item;
        }

        double average = (double)sum / _grades.Count();
        return average;
    }

    public override string ToString()
    {
        return GetName();
    }
}
