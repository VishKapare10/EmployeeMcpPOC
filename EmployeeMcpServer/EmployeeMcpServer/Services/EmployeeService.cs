
using EmployeeMcpServer.Models;

namespace EmployeeMcpServer.Services;

public class EmployeeService
{
    private readonly List<Employee> _employees = new()
    {
        new Employee
        {
            Id = 101,
            Name = "Rahul Sharma",
            Email = "rahul@company.com",
            Department = "IT",
            Designation = "Software Engineer",
            Salary = 75000
        },
        new Employee
        {
            Id = 102,
            Name = "Priya Patil",
            Email = "priya@company.com",
            Department = "HR",
            Designation = "HR Manager",
            Salary = 85000
        },
        new Employee
        {
            Id = 103,
            Name = "Amit Kulkarni",
            Email = "amit@company.com",
            Department = "Finance",
            Designation = "Finance Analyst",
            Salary = 65000
        }
    };

    public List<Employee> GetAllEmployees()
    {
        return _employees;
    }

    public Employee? GetEmployeeById(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public Employee AddEmployee(Employee employee)
    {
        employee.Id = _employees.Count == 0
            ? 101
            : _employees.Max(e => e.Id) + 1;

        _employees.Add(employee);

        return employee;
    }

    public bool UpdateEmployee(Employee employee)
    {
        var existingEmployee = GetEmployeeById(employee.Id);

        if (existingEmployee == null)
            return false;

        existingEmployee.Name = employee.Name;
        existingEmployee.Email = employee.Email;
        existingEmployee.Department = employee.Department;
        existingEmployee.Designation = employee.Designation;
        existingEmployee.Salary = employee.Salary;

        return true;
    }

    public bool DeleteEmployee(int id)
    {
        var employee = GetEmployeeById(id);

        if (employee == null)
            return false;

        _employees.Remove(employee);

        return true;
    }
}
