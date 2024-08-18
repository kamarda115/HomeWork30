namespace ex1;

public class FirstNameComparer : IComparer<Employee>
{
    public int Compare(Employee? x, Employee? y)
    {
        return string.Compare(x?.FirstName, y?.FirstName, StringComparison.Ordinal);
    }
}