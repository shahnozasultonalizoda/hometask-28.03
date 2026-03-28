namespace Task1;

public class Teacher : Person
{
    private int _numCourses = 0;
    private List<string> _courses = new List<string>();

    public Teacher(string Name, string Address, int NumCourses) : base(Name, Address)
    {
        _numCourses = NumCourses;
    }


    public bool AddCourse(string course)
    {
        if (_courses.Contains(course))
        {
            return false;
        }
        _courses.Add(course);
        return true;
    }
    public bool RemoveCourse(string course)
    {
        if (_courses.Contains(course))
        {
            _courses.Remove(course);
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return GetName();
    }
}
