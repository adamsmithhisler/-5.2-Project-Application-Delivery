
// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 13, 2026
// Purpose: Employee Management System - Final Project
// Demonstrates SQLite CRUD operations, abstraction,
// constructors, inheritance, composition, and polymorphism.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Linq;
using Microsoft.Data.Sqlite;

internal static class Program
{
    // PRIVATE: Database access is managed through this object.
    private static readonly EmployeeDatabase Database = new();

    private static void Main()
    {
        try
        {
            Database.Initialize();
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unable to initialize SQLite: {ex.Message}");
            return;
        }

        Console.WriteLine(
            $"Database file: {Database.DatabasePath}");

        Console.WriteLine(
            "Employee changes are saved to SQLite.");

        bool running = true;

        while (running)
        {
            ShowMenu();

            Console.Write("\nEnter your selection: ");
            string? choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        AddEmployee();
                        break;

                    case "2":
                        RemoveEmployee();
                        break;

                    case "3":
                        UpdateEmployee();
                        break;

                    case "4":
                        DisplayEmployees(Database.GetAllEmployees());
                        break;

                    case "5":
                        FilterEmployees();
                        break;

                    case "6":
                        ViewEmployee();
                        break;

                    case "7":
                        DisplayWorkSummaries();
                        break;

                    case "8":
                        SearchEmployees();
                        break;

                    case "9":
                        DisplayStatistics();
                        break;

                    case "10":
                        ExportEmployeesToCsv();
                        break;

                    case "0":
                        if (Confirm("Are you sure you want to exit?"))
                            running = false;
                        break;

                    case null:
                        running = false;
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid menu selection.");
                        break;
                }
            }
            catch (SqliteException ex)
            {
                Console.WriteLine(
                    $"Database operation failed: {ex.Message}");
            }
        }

        Console.WriteLine(
            "\nThank you for using the Employee Management System.");
    }

    private static void ShowMenu()
    {
        Console.WriteLine("\n=====================================");
        Console.WriteLine("      EMPLOYEE MANAGEMENT SYSTEM");
        Console.WriteLine(" FINAL PROJECT | ADAM SMITHHISLER");
        Console.WriteLine("=====================================");
        Console.WriteLine("Welcome! Select an option below.");

        Console.WriteLine("1. Add a new employee");
        Console.WriteLine("2. Remove an employee");
        Console.WriteLine("3. Update employee information");
        Console.WriteLine("4. Display all employees");
        Console.WriteLine("5. Filter employees by type");
        Console.WriteLine("6. View employee details by ID");
        Console.WriteLine("7. Display employee work summaries");
        Console.WriteLine("8. Search employees by name or department");
        Console.WriteLine("9. Employee statistics and payroll estimates");
        Console.WriteLine("10. Export employee records to CSV");
        Console.WriteLine("0. Exit application");
    }

    // CREATE: Add a new employee to the database.
    private static void AddEmployee()
    {
        string? type = SelectType();
        if (type == null)
            return;

        // ABSTRACTION: Instantiate a concrete employee type.
        Employee employee = type switch
        {
            "Administrative" => new AdministrativeEmployee(),
            "Shop Floor" => new ShopFloorEmployee(),
            _ => new TemporaryEmployee()
        };

        employee.FullName = Required("Full name");
        employee.Department = Required("Department");
        employee.HireDate = ReadDate(
            "Hire date (YYYY-MM-DD)");

        // COMPOSITION: Build contact information.
        employee.Contact = new ContactInformation(
            Required("Phone number"),
            ReadEmail("Email address"));

        switch (employee)
        {
            case AdministrativeEmployee admin:
                admin.JobTitle = Required("Job title");
                admin.OfficeLocation = Required("Office location");
                admin.AnnualSalary = ReadMoney("Annual salary");
                break;

            case ShopFloorEmployee shop:
                shop.WorkShift = Required("Work shift");
                shop.ProductionArea = Required("Production area");
                shop.HourlyRate = ReadMoney("Hourly rate");
                break;

            case TemporaryEmployee temp:
                temp.StaffingAgency = Required("Staffing agency");
                temp.ContractStart = ReadDate(
                    "Contract start (YYYY-MM-DD)");
                temp.ContractEnd = ReadContractEnd(
                    temp.ContractStart);
                break;
        }

        Console.WriteLine("\nReview the new employee:");
        DisplayDetails(employee);

        if (!Confirm("Save this employee to SQLite?"))
        {
            Console.WriteLine("Addition canceled.");
            return;
        }

        int id = Database.AddEmployee(employee);

        Console.WriteLine(
            $"Employee {id} saved to SQLite successfully.");
    }

    // DELETE: Remove the employee record from SQLite.
    private static void RemoveEmployee()
    {
        Employee? employee = FindEmployee();

        if (employee == null)
            return;

        DisplayDetails(employee);

        if (!Confirm(
            "Permanently delete this employee from SQLite?"))
        {
            Console.WriteLine("Removal canceled.");
            return;
        }

        Console.WriteLine(
            Database.DeleteEmployee(employee.EmployeeId)
                ? "Employee removed from SQLite."
                : "No record was deleted.");
    }

    // UPDATE: Modify an employee record.
    private static void UpdateEmployee()
    {
        Employee? employee = FindEmployee();

        if (employee == null)
            return;

        DisplayDetails(employee);

        Console.WriteLine("\nSelect the field to update:");
        Console.WriteLine("1. Full name");
        Console.WriteLine("2. Department");
        Console.WriteLine("3. Hire date");
        Console.WriteLine("4. Phone number");
        Console.WriteLine("5. Email address");

        switch (employee)
        {
            case AdministrativeEmployee:
                Console.WriteLine("6. Job title");
                Console.WriteLine("7. Office location");
                Console.WriteLine("8. Annual salary");
                break;

            case ShopFloorEmployee:
                Console.WriteLine("6. Work shift");
                Console.WriteLine("7. Production area");
                Console.WriteLine("8. Hourly rate");
                break;

            case TemporaryEmployee:
                Console.WriteLine("6. Staffing agency");
                Console.WriteLine("7. Contract start");
                Console.WriteLine("8. Contract end");
                break;
        }

        Console.WriteLine("0. Cancel");
        Console.Write("Selection: ");

        string? field = Console.ReadLine()?.Trim();

        Action? change = field switch
        {
            "1" => TextChange(
                v => employee.FullName = v, "Full name"),

            "2" => TextChange(
                v => employee.Department = v, "Department"),

            "3" => DateChange(
                v => employee.HireDate = v, "Hire date"),

            "4" => TextChange(
                v => employee.Contact.Phone = v, "Phone"),

            "5" => EmailChange(
                v => employee.Contact.Email = v, "Email"),

            "6" or "7" or "8" => CategoryChange(
                employee, field),

            _ => null
        };

        if (change == null)
        {
            Console.WriteLine(
                "Update canceled or invalid selection.");
            return;
        }

        if (!Confirm("Save this change to SQLite?"))
        {
            Console.WriteLine("Update canceled.");
            return;
        }

        change();

        if (Database.UpdateEmployee(employee))
        {
            Console.WriteLine(
                "Employee updated successfully.");
            DisplayDetails(employee);
        }
        else
        {
            Console.WriteLine(
                "Employee was not found in the database.");
        }
    }

    // CATEGORY-SPECIFIC FIELD UPDATES.
    private static Action? CategoryChange(
        Employee employee, string field)
    {
        if (employee is AdministrativeEmployee admin)
        {
            return field switch
            {
                "6" => TextChange(
                    v => admin.JobTitle = v,
                    "Job title"),

                "7" => TextChange(
                    v => admin.OfficeLocation = v,
                    "Office location"),

                "8" => MoneyChange(
                    v => admin.AnnualSalary = v,
                    "Annual salary"),

                _ => null
            };
        }

        if (employee is ShopFloorEmployee shop)
        {
            return field switch
            {
                "6" => TextChange(
                    v => shop.WorkShift = v,
                    "Work shift"),

                "7" => TextChange(
                    v => shop.ProductionArea = v,
                    "Production area"),

                "8" => MoneyChange(
                    v => shop.HourlyRate = v,
                    "Hourly rate"),

                _ => null
            };
        }

        if (employee is TemporaryEmployee temp)
        {
            switch (field)
            {
                case "6":
                    return TextChange(
                        v => temp.StaffingAgency = v,
                        "Staffing agency");

                case "7":
                    DateTime start = ReadDate(
                        "Contract start (YYYY-MM-DD)");

                    if (start > temp.ContractEnd)
                    {
                        Console.WriteLine(
                            "Start cannot be after contract end.");
                        return null;
                    }

                    return () => temp.ContractStart = start;

                case "8":
                    DateTime end = ReadContractEnd(
                        temp.ContractStart);

                    return () => temp.ContractEnd = end;
            }
        }

        return null;
    }

    // READ: Display employee records retrieved from SQLite.
    private static void DisplayEmployees(
        IEnumerable<Employee> employees)
    {
        List<Employee> results = employees
            .OrderBy(e => e.EmployeeId)
            .ToList();

        Console.WriteLine("\nEMPLOYEE DIRECTORY (SQLite)");

        Console.WriteLine(
            $"{"ID",-8} {"NAME",-22} {"TYPE",-17} {"DEPARTMENT",-22}");

        Console.WriteLine(new string('-', 74));

        if (results.Count == 0)
        {
            Console.WriteLine(
                "No employee records match the criteria.");
            return;
        }

        foreach (Employee employee in results)
        {
            Console.WriteLine(
                $"{employee.EmployeeId,-8} " +
                $"{employee.FullName,-22} " +
                $"{employee.EmployeeType,-17} " +
                $"{employee.Department,-22}");
        }
    }

    private static void FilterEmployees()
    {
        string? type = SelectType();

        if (type != null)
            DisplayEmployees(Database.GetEmployeesByType(type));
    }

    // POLYMORPHISM: Each derived type generates its own summary.
    private static void DisplayWorkSummaries()
    {
        Console.WriteLine(
            "\nEMPLOYEE WORK SUMMARIES (SQLite)");

        List<Employee> employees = Database.GetAllEmployees();

        if (employees.Count == 0)
        {
            Console.WriteLine("No employees available.");
            return;
        }

        foreach (Employee employee in employees)
        {
            IEmployeeSummary summary = employee;

            Console.WriteLine(
                $"\nEmployee ID: {employee.EmployeeId}");

            Console.WriteLine(summary.GetWorkSummary());
            Console.WriteLine(new string('-', 65));
        }
    }

    // SEARCH: Filter persisted employee data by name or department.
    private static void SearchEmployees()
    {
        Console.Write("\nSearch name or department (blank to cancel): ");
        string? search = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(search))
        {
            Console.WriteLine("Search canceled.");
            return;
        }

        List<Employee> matches = Database.GetAllEmployees()
            .Where(e => e.FullName.Contains(search,
                            StringComparison.OrdinalIgnoreCase) ||
                        e.Department.Contains(search,
                            StringComparison.OrdinalIgnoreCase))
            .ToList();

        Console.WriteLine($"\nSearch results for: {search}");
        DisplayEmployees(matches);
    }

    // STATISTICS: Totals by class and payroll estimates.
    // Temporary employees have no compensation field, so their
    // pay cannot be included in the estimates.
    private static void DisplayStatistics()
    {
        List<Employee> employees = Database.GetAllEmployees();
        List<AdministrativeEmployee> admins = employees
            .OfType<AdministrativeEmployee>().ToList();
        List<ShopFloorEmployee> shop = employees
            .OfType<ShopFloorEmployee>().ToList();
        int temporaryCount = employees.OfType<TemporaryEmployee>().Count();

        decimal annualSalaries = admins.Sum(e => e.AnnualSalary);
        decimal totalHourlyRates = shop.Sum(e => e.HourlyRate);
        const int hoursPerYear = 40 * 52;
        decimal estimatedShopAnnual = totalHourlyRates * hoursPerYear;

        Console.WriteLine("\nEMPLOYEE STATISTICS & PAYROLL ESTIMATES");
        Console.WriteLine(new string('-', 55));
        Console.WriteLine($"Total employees: {employees.Count}");
        Console.WriteLine($"Administrative: {admins.Count}");
        Console.WriteLine($"Shop Floor: {shop.Count}");
        Console.WriteLine($"Temporary: {temporaryCount}");
        Console.WriteLine();
        Console.WriteLine($"Administrative annual salaries: {annualSalaries:C}");
        Console.WriteLine($"Combined shop hourly rates: {totalHourlyRates:C} per hour");
        Console.WriteLine($"Estimated annual shop wages: {estimatedShopAnnual:C}");
        Console.WriteLine($"Estimated known annual payroll: {(annualSalaries + estimatedShopAnnual):C}");
        Console.WriteLine();
        Console.WriteLine("Estimates assume 40 hours/week for 52 weeks for each");
        Console.WriteLine("shop-floor employee. Overtime, benefits, taxes, and");
        Console.WriteLine("temporary-worker pay are excluded; no hours are tracked.");
    }

    // EXPORT: Create a portable CSV containing all employee fields.
    // Values are quoted and CSV-formula prefixes are escaped so the
    // file opens more safely in spreadsheet applications.
    private static void ExportEmployeesToCsv()
    {
        List<Employee> employees = Database.GetAllEmployees();
        if (employees.Count == 0)
        {
            Console.WriteLine("There are no employees to export.");
            return;
        }

        if (!Confirm($"Export {employees.Count} employee records to CSV?"))
        {
            Console.WriteLine("Export canceled.");
            return;
        }

        string exportFolder = Path.Combine(
            Environment.CurrentDirectory, "exports");
        string fileName = "employees_" +
            DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".csv";
        string outputPath = Path.Combine(exportFolder, fileName);

        string[] header =
        {
            "EmployeeId", "EmployeeType", "FullName", "Department",
            "HireDate", "Phone", "Email", "JobTitle", "OfficeLocation",
            "AnnualSalary", "WorkShift", "ProductionArea", "HourlyRate",
            "StaffingAgency", "ContractStart", "ContractEnd"
        };

        var lines = new List<string>
        {
            string.Join(",", header.Select(CsvField))
        };

        foreach (Employee employee in employees)
        {
            var admin = employee as AdministrativeEmployee;
            var shop = employee as ShopFloorEmployee;
            var temp = employee as TemporaryEmployee;

            string[] values =
            {
                employee.EmployeeId.ToString(CultureInfo.InvariantCulture),
                employee.EmployeeType,
                employee.FullName,
                employee.Department,
                employee.HireDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                employee.Contact.Phone,
                employee.Contact.Email,
                admin?.JobTitle ?? "",
                admin?.OfficeLocation ?? "",
                admin?.AnnualSalary.ToString(CultureInfo.InvariantCulture) ?? "",
                shop?.WorkShift ?? "",
                shop?.ProductionArea ?? "",
                shop?.HourlyRate.ToString(CultureInfo.InvariantCulture) ?? "",
                temp?.StaffingAgency ?? "",
                temp?.ContractStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
                temp?.ContractEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? ""
            };

            lines.Add(string.Join(",", values.Select(CsvField)));
        }

        try
        {
            Directory.CreateDirectory(exportFolder);
            File.WriteAllLines(outputPath, lines, new UTF8Encoding(true));
            Console.WriteLine($"Exported {employees.Count} employees to:");
            Console.WriteLine(outputPath);
            Console.WriteLine("CSV contains contact and compensation details; share carefully.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not write CSV: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"CSV permission error: {ex.Message}");
        }
    }

    // Escapes CSV delimiters, quotes, and spreadsheet-formula input.
    private static string CsvField(string? value)
    {
        string text = value ?? "";
        if (text.Length > 0 && "=+-@\t\r".Contains(text[0]))
            text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    private static void ViewEmployee()
    {
        Employee? employee = FindEmployee();

        if (employee != null)
            DisplayDetails(employee);
    }

    private static Employee? FindEmployee()
    {
        Console.Write("\nEmployee ID (0 to cancel): ");
        string? input = Console.ReadLine();

        if (input == "0")
            return null;

        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Invalid employee ID.");
            return null;
        }

        Employee? employee = Database.GetEmployeeById(id);

        if (employee == null)
            Console.WriteLine("No employee found with that ID.");

        return employee;
    }

    private static void DisplayDetails(Employee employee)
    {
        Console.WriteLine("\nEMPLOYEE DETAILS");

        Console.WriteLine(
            $"ID: {(employee.EmployeeId == 0 ? "Pending" : employee.EmployeeId)}");

        Console.WriteLine($"Name: {employee.FullName}");
        Console.WriteLine($"Type: {employee.EmployeeType}");
        Console.WriteLine($"Department: {employee.Department}");
        Console.WriteLine($"Hire date: {employee.HireDate:yyyy-MM-dd}");
        Console.WriteLine($"Phone: {employee.Contact.Phone}");
        Console.WriteLine($"Email: {employee.Contact.Email}");

        switch (employee)
        {
            case AdministrativeEmployee admin:
                Console.WriteLine($"Job title: {admin.JobTitle}");
                Console.WriteLine($"Office: {admin.OfficeLocation}");
                Console.WriteLine(
                    $"Annual salary: {admin.AnnualSalary:C}");
                break;

            case ShopFloorEmployee shop:
                Console.WriteLine($"Shift: {shop.WorkShift}");
                Console.WriteLine(
                    $"Production area: {shop.ProductionArea}");
                Console.WriteLine(
                    $"Hourly rate: {shop.HourlyRate:C}");
                break;

            case TemporaryEmployee temp:
                Console.WriteLine(
                    $"Staffing agency: {temp.StaffingAgency}");
                Console.WriteLine(
                    $"Contract start: {temp.ContractStart:yyyy-MM-dd}");
                Console.WriteLine(
                    $"Contract end: {temp.ContractEnd:yyyy-MM-dd}");
                break;
        }
    }

    private static string? SelectType()
    {
        Console.WriteLine("\nEMPLOYEE TYPES");

        Console.WriteLine("1. Administrative");
        Console.WriteLine("2. Shop Floor");
        Console.WriteLine("3. Temporary");
        Console.WriteLine("0. Back");

        Console.Write("Selection: ");

        return Console.ReadLine()?.Trim() switch
        {
            "1" => "Administrative",
            "2" => "Shop Floor",
            "3" => "Temporary",
            _ => null
        };
    }

    // PRIVATE HELPER METHODS: Preserve Week 3 access specifiers.
    private static Action TextChange(
        Action<string> setter, string label)
    {
        string value = Required(label);
        return () => setter(value);
    }

    private static Action EmailChange(
        Action<string> setter, string label)
    {
        string value = ReadEmail(label);
        return () => setter(value);
    }

    private static Action DateChange(
        Action<DateTime> setter, string label)
    {
        DateTime value = ReadDate(
            label + " (YYYY-MM-DD)");

        return () => setter(value);
    }

    private static Action MoneyChange(
        Action<decimal> setter, string label)
    {
        decimal value = ReadMoney(label);
        return () => setter(value);
    }

    private static string Required(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? value = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("A value is required.");
        }
    }

    private static string ReadEmail(string label)
    {
        while (true)
        {
            string value = Required(label);

            if (value.Contains('@') && value.Contains('.'))
                return value;

            Console.WriteLine("Enter a valid email address.");
        }
    }

    private static DateTime ReadDate(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? value = Console.ReadLine();

            if (DateTime.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return date;
            }

            Console.WriteLine("Use YYYY-MM-DD format.");
        }
    }

    private static DateTime ReadContractEnd(DateTime start)
    {
        while (true)
        {
            DateTime end = ReadDate(
                "Contract end (YYYY-MM-DD)");

            if (end >= start)
                return end;

            Console.WriteLine(
                "Contract end cannot be before contract start.");
        }
    }

    private static decimal ReadMoney(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? value = Console.ReadLine();

            if (decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) && amount > 0)
            {
                return amount;
            }

            Console.WriteLine(
                "Enter a positive numeric amount.");
        }
    }

    private static bool Confirm(string message)
    {
        while (true)
        {
            Console.Write($"{message} (Y/N): ");
            string? input = Console.ReadLine()?
                .Trim()
                .ToUpperInvariant();

            if (input is "Y" or "YES")
                return true;

            if (input is "N" or "NO")
                return false;

            Console.WriteLine("Please enter Y or N.");
        }
    }
}
