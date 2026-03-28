using Task1;

Student student1 = new Student( "Sharom","Dushanbe", 21 );

Student student2 = new Student( "Surush","Dushanbe", 19 );

student2.AddCourseGrade("HTML", 1000);

student1.AddCourseGrade("Js",35);

student1.AddCourseGrade("C++",90);

Console.WriteLine(student1.GetAverage());

Console.WriteLine(student1.ToString());
student1.PrintGrades();
Console.WriteLine(student2.GetAverage());
Console.WriteLine(student2.ToString());
student2.PrintGrades();
