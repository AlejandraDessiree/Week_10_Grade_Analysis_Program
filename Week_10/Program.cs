// Week 10 - Alejandra Arauz - HCC
using static System.Console;

class Program
{
    static void Main(string[] args)
    {
        GradeBook.GradeBook_Students();
    }
}

class GradeBook
{
    public static void GradeBook_Students()
    {
        double[,] grades = {
            {85, 90, 78, 92},   // Student 0
            {70, 88, 82, 85},   // Student 1
            {95, 91, 89, 94},   // Student 2
            {65, 43, 95, 58}    // Student 3
        };

        int numberStudents = grades.GetLength(0);
        int numberAssignments = grades.GetLength(1);

        double maxValue = double.MaxValue;
        double minValue = double.MinValue;
        double Total = 0;
        int totalGrades = numberAssignments * numberStudents;

        for (int i = 0; i < numberStudents; i++)
        {
            for (int j = 0; j < numberAssignments; j++)
            {
                double nota = grades[i, j];
                if (nota < minValue) minValue = nota;
                if (nota > maxValue) maxValue = nota;
                Total += nota;
            }
        }

        double generalAvg = Total / totalGrades;

        Console.WriteLine("=== Report ===");
        Console.WriteLine($"Lowest grade: {minValue}");
        Console.WriteLine($"Highest grade: {maxValue}");
        Console.WriteLine($"General average: {generalAvg:F2}");

        Console.WriteLine();

        Console.WriteLine("=== Average per Student ===");
        for (int i = 0; i < numberStudents; i++)
        {
            double sumaEst = 0;
            for (int j = 0; j < numberAssignments; j++)
            {
                sumaEst += grades[i, j];
            }
            double promedioEst = sumaEst / numberAssignments;
            Console.WriteLine($"Student {i + 1}: {promedioEst:F2}");
        }
    }
}