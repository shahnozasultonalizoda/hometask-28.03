namespace Hometask1;

public class Teacher : Person
{
    private int numCourses = 0;
    private string[] courses = new string[10];

    public Teacher(string name, string address) : base(name, address)
    {
    }

    public bool AddCourseGrade(string course)
    {
        for (int i = 0; i < numCourses; i++)
        {
            if (courses[i] == course)
                return false;
        }
        if (numCourses < courses.Length)
        {
            courses[numCourses] = course;
            numCourses++;
            return true;
        }
    }

    //ili
    // public bool AddCourse(string course)
    // {
    //     if (courses.Contains(course))
    //         return false;

    //     courses.Add(course);
    //     return true;
    // }

    public  bool RemoveCourse(string course)
    {
        for(int i=0; i<numCourses; i++)
        {
            if(courses[i] == course)
            course.Remove();
        }
    }


}