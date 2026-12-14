
// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 13, 2026
// Purpose: Represents manufacturing employees.
// Demonstrates inheritance, constructors, and polymorphism.

using System;

public class ShopFloorEmployee : Employee
{
    public string WorkShift { get; set; } = "";
    public string ProductionArea { get; set; } = "";
    public decimal HourlyRate { get; set; }

    // DEFAULT CONSTRUCTOR
    public ShopFloorEmployee() : base()
    {
    }

    // PARAMETERIZED CONSTRUCTOR
    public ShopFloorEmployee(
        int employeeId,
        string fullName,
        string department,
        DateTime hireDate,
        ContactInformation contact,
        string workShift,
        string productionArea,
        decimal hourlyRate)
        : base(employeeId, fullName, department, hireDate, contact)
    {
        WorkShift = workShift;
        ProductionArea = productionArea;
        HourlyRate = hourlyRate;
    }

    public override string EmployeeType => "Shop Floor";

    // POLYMORPHISM: Specialized production summary.
    public override string GetWorkSummary()
    {
        return $"{FormatSummaryPrefix()} | " +
               $"Shift: {WorkShift} | " +
               $"Production Area: {ProductionArea} | " +
               $"Hourly Rate: {HourlyRate:C}";
    }
}
