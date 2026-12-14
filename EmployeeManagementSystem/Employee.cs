
// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 13, 2026
// Purpose: Abstract base class for all employee types.
// Demonstrates abstraction, constructors, and access specifiers.

using System;

public abstract class Employee : IEmployeeSummary
{
    // ENCAPSULATION: Private employee data.
    private int _employeeId;
    private string _fullName = "";
    private string _department = "";
    private ContactInformation _contact = new();

    public int EmployeeId
    {
        get => _employeeId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            _employeeId = value;
        }
    }

    public string FullName
    {
        get => _fullName;
        set => _fullName = value?.Trim() ?? "";
    }

    public string Department
    {
        get => _department;
        set => _department = value?.Trim() ?? "";
    }

    public DateTime HireDate { get; set; }

    // COMPOSITION: Employee contains ContactInformation.
    public ContactInformation Contact
    {
        get => _contact;
        set => _contact = value ??
            throw new ArgumentNullException(nameof(value));
    }

    // DEFAULT CONSTRUCTOR
    protected Employee()
    {
    }

    // PARAMETERIZED CONSTRUCTOR
    protected Employee(
        int employeeId,
        string fullName,
        string department,
        DateTime hireDate,
        ContactInformation contact)
    {
        EmployeeId = employeeId;
        FullName = fullName;
        Department = department;
        HireDate = hireDate;
        Contact = contact;
    }

    // ABSTRACTION: Derived classes implement these members.
    public abstract string EmployeeType { get; }

    public abstract string GetWorkSummary();

    // PROTECTED: Available to derived employee classes.
    protected string FormatSummaryPrefix()
    {
        return $"{FullName} | {EmployeeType}";
    }
}
