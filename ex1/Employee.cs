namespace ex1;

public class Employee
{
    public string FirstName { get; }
    public string LastName { get; }
    public int BirthYear { get; }
    public decimal Salary { get; }

    public Employee(string firstName, string lastName, int birthYear, decimal salary)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
        Salary = salary;
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName}, {BirthYear}, {Salary:C}";
    }
}