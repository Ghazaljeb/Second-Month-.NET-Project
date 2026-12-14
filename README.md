A robust console-based Personal Finance Tracker developed in C# to manage daily transactions, categorize expenses, and generate summary reports. This project demonstrates core Object-Oriented Programming (OOP) principles, robust error handling, and persistent data management in .NET.

- **Language:** C# (.NET Core / .NET 6+)
- **Paradigms:** Object-Oriented Programming (OOP) - Encapsulation, Modularity
- **File I/O:** `System.IO` for logging and reading data
- **Error Handling:** Exception Handling (`try-catch`, custom validation)

The project follows a clean separation of concerns:
- `Transaction.cs`: Represents the core data model for financial records.
- `AppDbContext.cs`: Manages data persistence, file reading, and writing operations.
- `ReportService.cs`: Handles business logic, calculations, and reporting.
- `Program.cs`: The entry point providing the CLI user interface.

