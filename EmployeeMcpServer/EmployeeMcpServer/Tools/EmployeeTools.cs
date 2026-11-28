
using System.ComponentModel;
using System.Text.Json;
using EmployeeMcpServer.Models;
using EmployeeMcpServer.Services;
using ModelContextProtocol.Server;

namespace EmployeeMcpServer.Tools;

[McpServerToolType]
public static class EmployeeTools
{
    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented = true
        };

    // TOOL 1: Get all employees
    [McpServerTool(Name = "get_all_employees")]
    [Description("Retrieves all employees from the employee management system.")]
    public static string GetAllEmployees(
        EmployeeService employeeService)
    {
        var employees = employeeService.GetAllEmployees();

        return JsonSerializer.Serialize(employees, JsonOptions);
    }

    // TOOL 2: Get employee by ID
    [McpServerTool(Name = "get_employee_by_id")]
    [Description("Retrieves an employee using their unique employee ID.")]
    public static string GetEmployeeById(
        [Description("Unique employee ID")] int id,
        EmployeeService employeeService)
    {
        var employee = employeeService.GetEmployeeById(id);

        if (employee == null)
        {
            return $"Employee with ID {id} was not found.";
        }

        return JsonSerializer.Serialize(employee, JsonOptions);
    }

    // TOOL 3: Add employee
    [McpServerTool(Name = "add_employee")]
    [Description("Adds a new employee with name, email, department, designation and salary.")]
    public static string AddEmployee(
        [Description("Employee full name")] string name,
        [Description("Employee email address")] string email,
        [Description("Department name")] string department,
        [Description("Employee designation")] string designation,
        [Description("Annual or monthly salary amount, consistent with the application data")] decimal salary,
        EmployeeService employeeService)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(department) ||
            string.IsNullOrWhiteSpace(designation) ||
            salary <= 0)
        {
            return "Invalid employee details. All fields are required and salary must be greater than zero.";
        }

        var employee = new Employee
        {
            Name = name,
            Email = email,
            Department = department,
            Designation = designation,
            Salary = salary
        };

        var addedEmployee = employeeService.AddEmployee(employee);

        return JsonSerializer.Serialize(addedEmployee, JsonOptions);
    }

    // TOOL 4: Update employee
    [McpServerTool(Name = "update_employee")]
    [Description("Updates an existing employee's name, email, department, designation and salary using employee ID.")]
    public static string UpdateEmployee(
        [Description("Unique employee ID")] int id,
        [Description("Updated employee full name")] string name,
        [Description("Updated email address")] string email,
        [Description("Updated department")] string department,
        [Description("Updated designation")] string designation,
        [Description("Updated salary amount")] decimal salary,
        EmployeeService employeeService)
    {
        if (id <= 0 ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(department) ||
            string.IsNullOrWhiteSpace(designation) ||
            salary <= 0)
        {
            return "Invalid employee details.";
        }

        var employee = new Employee
        {
            Id = id,
            Name = name,
            Email = email,
            Department = department,
            Designation = designation,
            Salary = salary
        };

        var isUpdated = employeeService.UpdateEmployee(employee);

        if (!isUpdated)
        {
            return $"Employee with ID {id} was not found.";
        }

        return $"Employee with ID {id} updated successfully.";
    }

    // TOOL 5: Delete employee
    [McpServerTool(Name = "delete_employee")]
    [Description("Permanently deletes an employee record using employee ID. This operation is destructive.")]
    public static string DeleteEmployee(
        [Description("Unique employee ID to delete")] int id,
        EmployeeService employeeService)
    {
        if (id <= 0)
        {
            return "Invalid employee ID.";
        }

        var isDeleted = employeeService.DeleteEmployee(id);

        if (!isDeleted)
        {
            return $"Employee with ID {id} was not found.";
        }

        return $"Employee with ID {id} deleted successfully.";
    }
}
