
// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 13, 2026
// Purpose: Represents administrative employees.
// Demonstrates inheritance, constructors, and polymorphism.

using System;

public class AdministrativeEmployee : Employee
{
    public string JobTitle { get; set; } = "";
    public string OfficeLocation { get; set; } = "";
    public decimal AnnualSalary { get; set; }

    // DEFAULT CONSTRUCTOR
    public AdministrativeEmployee() : base()
    {
    }

    // PARAMETERIZED CONSTRUCTOR
    public AdministrativeEmployee(
        int employeeId,
        string fullName,
        string department,
        DateTime hireDate,
        ContactInformation contact,
        string jobTitle,
        string officeLocation,
        decimal annualSalary)
        : base(employeeId, fullName, department, hireDate, contact)
    {
        JobTitle = jobTitle;
        OfficeLocation = officeLocation;
        AnnualSalary = annualSalary;
    }

    public override string EmployeeType => "Administrative";

    // POLYMORPHISM: Specialized administrative summary.
    public override string GetWorkSummary()
    {
        return $"{FormatSummaryPrefix()} | " +
               $"Job Title: {JobTitle} | " +
               $"Office: {OfficeLocation} | " +
               $"Annual Salary: {AnnualSalary:C}";
    }
}
