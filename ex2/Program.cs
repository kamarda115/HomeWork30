namespace ex2;

internal abstract class Program
{
    private static void Main()
    {
        var employees = new EmployeeCollection
        {
            new("John", "Doe", 1985, 50000),
            new("Jane", "Smith", 1990, 55000),
            new("Emily", "Davis", 1992, 45000),
            new("Alex", "Johnson", 1987, 60000)
        };

        foreach (var employee in employees)
        {
            Console.WriteLine($"{employee.FirstName} {employee.LastName}, {employee.BirthYear}, {employee.Salary:C}");
        }
    }
}