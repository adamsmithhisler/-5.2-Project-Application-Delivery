
# Employee Management System

**C# / .NET 10 | SQLite | Object-Oriented Programming | SDC320L Final Project**

A console-based employee management application designed around a fictional manufacturing workforce. It maintains Administrative, Shop Floor, and Temporary employees in a persistent SQLite database. The project demonstrates object-oriented design, input validation, and full Create, Read, Update, and Delete (CRUD) operations.

## Application Features

| Menu | Feature | Description |
|---|---|---|
| 1 | Add employee | Create an Administrative, Shop Floor, or Temporary employee and save the record to SQLite. |
| 2 | Remove employee | Delete an employee by ID after confirmation. |
| 3 | Update employee | Edit common or type-specific employee information and save the changes. |
| 4 | Display all employees | Retrieve a directory of employees stored in SQLite. |
| 5 | Filter by type | Display only Administrative, Shop Floor, or Temporary employees. |
| 6 | View details by ID | Retrieve an individual employee's complete information. |
| 7 | Work summaries | Show a different work summary for each employee type using polymorphism. |
| 8 | Search employees | Case-insensitive search by employee name or department. |
| 9 | Statistics and payroll estimates | Show employee counts by type and annualized payroll estimates from available salary/rate data. |
| 10 | Export to CSV | Export employee data to a timestamped CSV file in the `exports` folder. |
| 0 | Exit | Close the application. |

## Technologies

- **C#** and **.NET 10** — application language and runtime.
- **Microsoft.Data.Sqlite 10.0.15** — SQLite data access through parameterized SQL.
- **SQLite** — local persistent database (`employees.db`).
- **Visual Studio Code** and the **.NET CLI** — development and execution.
- **Git / GitHub** — version control and project delivery.

## Getting Started

**Requirements:** Install the .NET 10 SDK. A separate SQLite server is not required.

1. Open a terminal in the folder containing `EmployeeManagementSystem.csproj`.
2. Restore dependencies, build, and launch:

   ```powershell
   dotnet restore
   dotnet build
   dotnet run
   ```

3. Select a numbered menu option and follow the prompts.

On the first run, the application creates `employees.db` in its current working directory and seeds three **fictional** example employees: Sarah Miller (Administrative), James Wilson (Shop Floor), and Michael Davis (Temporary). Later changes are saved to the SQLite file and are intended to remain available after the application closes. To start over, first close the application, back up `employees.db`, and then remove the working copy before running again.

## Project Structure

```text
EmployeeManagementSystem/
├── AdministrativeEmployee.cs   # Administrative employee data and summaries
├── ContactInformation.cs       # Phone/email composition object
├── Employee.cs                 # Abstract base class and shared properties
├── EmployeeDatabase.cs         # SQLite initialization and CRUD queries
├── EmployeeManagementSystem.csproj
├── IEmployeeSummary.cs         # Common summary interface
├── Program.cs                  # Console menu, validation, search, reports, export
├── ShopFloorEmployee.cs        # Shop-floor employee data and summaries
├── TemporaryEmployee.cs        # Temporary employee data and summaries
├── .gitignore
└── README.md
```

The `employees.db` database and `exports/` directory are **generated at runtime** and should not be committed with personal or sensitive employee information.

## Object-Oriented Design

- **Abstraction:** `Employee` defines common fields and abstract members.
- **Inheritance:** `AdministrativeEmployee`, `ShopFloorEmployee`, and `TemporaryEmployee` extend `Employee`.
- **Polymorphism:** Each derived class provides its own `GetWorkSummary()` implementation.
- **Interface:** `IEmployeeSummary` defines the shared work-summary contract.
- **Composition:** Every employee has a `ContactInformation` object.
- **Encapsulation and access modifiers:** Private fields, public properties, and protected base-class members control access.
- **Constructors:** Default and parameterized constructors support interactive creation and rebuilding employees from database rows.

## Database Design and Persistence

`EmployeeDatabase.cs` provides SQLite connections and parameterized `INSERT`, `SELECT`, `UPDATE`, and `DELETE` commands. A single `Employees` table stores common fields (ID, employee type, name, department, hire date, phone, and email) plus nullable fields specific to each employee category. Records retrieved from SQLite are reconstructed as the appropriate derived C# employee class.

Dates are stored as ISO-formatted text (`yyyy-MM-dd`). Monetary values are stored as invariant-culture decimal text to preserve decimal precision.

## Reports and CSV Exports

**Payroll estimates:** Administrative salaries are summed directly. Shop-floor hourly rates are annualized using **40 hours per week × 52 weeks**. These are estimates, not actual payroll: overtime, benefits, taxes, hours worked, and temporary-worker compensation are not included.

**CSV export:** Menu option 10 creates a timestamped file under `exports/` with shared and type-specific employee fields. Exported records may include contact and compensation details, so review them before sharing. Add `exports/` to your `.gitignore` before committing the project.

## Project Demonstration

**Approximately five-minute walkthrough:** [YouTube demonstration link — add after recording]

The walkthrough will cover the class structure, employee creation and lookup, SQLite CRUD operations, searching, payroll statistics, and CSV export.

## Project Summary

This Employee Management System was developed as the five-phase final project for **SDC320L Advanced Object-Oriented Programming Using C# Lab**. The initial phase established the console user experience and employee model. Later phases introduced interfaces and polymorphism, abstract classes and constructors, appropriate access modifiers, and SQLite-backed data persistence. The final phase brings these components into one application and adds employee search, summary statistics, and CSV export to make the project more useful as a portfolio example. The result demonstrates a maintainable separation between user interaction, domain models, and database operations.

**Author:** Adam Smithhisler
