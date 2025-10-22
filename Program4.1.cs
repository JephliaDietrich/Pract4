namespace Pract4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person4 student = new Person4("Liza", 19, 2);
            student.GetStudentInfo();
            Console.WriteLine();

            Console.Write($"_New student_ ");
            Console.WriteLine();
            Student newStudent = new Student("Unknown", 0, "N/A", "N/A", 1);

            newStudent.EditStudent();
   

            Console.Write($"_New student information_ ");
            Console.WriteLine();
            Console.WriteLine();

            newStudent.GetStudentInfo();
            Console.WriteLine();
            Console.WriteLine($"_Information per module_");
            newStudent.strating1.InputSubjects();
            newStudent.strating2.subjects = newStudent.strating1.subjects;

            Console.WriteLine($"_Ranking for the semester_");
            newStudent.MyRating();


            Console.WriteLine($"_Detailed information for the entire semester_");
            newStudent.strating1.ShowDisciplinMark();
            newStudent.strating2.ShowDisciplinMark();


        }
    }
}
