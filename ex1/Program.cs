namespace ex1;

internal abstract class Program
{
    private static void Main()
    {
        var employees = new List<Employee>
        {
            new("John", "Doe", 1985, 50000),
            new("Jane", "Smith", 1990, 55000),
            new("Alex", "Johnson", 1987, 60000),
            new("Emily", "Davis", 1992, 45000)
        };

        employees.Sort(new FirstNameComparer());
        Console.WriteLine("Sorted by First Name:");
        employees.ForEach(Console.WriteLine);

        employees.Sort(new LastNameComparer());
        Console.WriteLine("\nSorted by Last Name:");
        employees.ForEach(Console.WriteLine);

        employees.Sort(new BirthYearComparer());
        Console.WriteLine("\nSorted by Birth Year:");
        employees.ForEach(Console.WriteLine);

        employees.Sort(new SalaryComparer());
        Console.WriteLine("\nSorted by Salary:");
        employees.ForEach(Console.WriteLine);
    }
}