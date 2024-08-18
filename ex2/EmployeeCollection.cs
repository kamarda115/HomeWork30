using System.Collections;
using ex1;

namespace ex2;

public class EmployeeCollection : IEnumerable<Employee>
{
    private readonly List<Employee> _employees = [];

    public void Add(Employee employee)
    {
        _employees.Add(employee);
    }

    public IEnumerator<Employee> GetEnumerator()
    {
        return _employees.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}