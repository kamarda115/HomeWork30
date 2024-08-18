namespace ex1;

public class BirthYearComparer : IComparer<Employee>
{
    public int Compare(Employee? x, Employee? y)
    {
        return x!.BirthYear.CompareTo(y!.BirthYear);
    }
}