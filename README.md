# Personal Finance Tracker (CLI)

A professional-grade, console-based Personal Finance Tracker developed in C#. This application allows users to manage daily transactions, categorize expenses, and generate detailed financial reports through a streamlined Command Line Interface (CLI).

## 🚀 Overview
This project demonstrates advanced software engineering principles, specifically focusing on **Clean Architecture** and the **Repository Pattern**. It is designed to be modular, allowing the data storage mechanism to be swapped (e.g., from JSON to SQLite) without altering the core business logic.

## ✨ Key Features
- **Transaction Management:** Seamlessly record income and expenses.
- **Dual-Mode Storage:** Support for both lightweight **JSON** files and robust **SQLite** databases.
- **Automated Data Initialization:** Automatic database and file setup via `DatabaseInitializer`.
- **Advanced Reporting:** Real-time calculation of balances and categorized spending summaries.
- **Robust Error Handling:** Graceful management of invalid inputs and I/O exceptions.

## 🛠 Technical Stack & Architecture

### Core Technologies
- **Language:** C# (.NET 8/Core)
- **Data Persistence:** JSON (File-based) & SQLite (Relational Database)
- **Querying:** LINQ (Language Integrated Query)

### Architectural Patterns
The project follows the **Separation of Concerns (SoC)** principle, divided into the following layers:

#### 1. Model Layer
- **`Transaction.cs`**: The core entity representing a financial record (Amount, Category, Date, Type).

#### 2. Data Access Layer (Repository Pattern)
To ensure loose coupling, the application uses an abstraction for data operations:
- **`IDataRepository.cs`**: Defines the contract for data persistence.
- **`JsonDataRepository.cs`**: Implements the interface for JSON-based file storage.
- **`SqliteDataRepository.cs`**: Implements the interface for SQLite database management.
- **`AppDbContext.cs`**: Manite the connection and data lifecycle.
- **`DatabaseInitializer.cs`**: Ensures the environment (files or DB) is ready upon application startup.

#### 3. Business Logic Layer
- **`ReportService.cs`**: Processes raw transaction data to generate meaningful insights, performing calculations and filtering using LINQ.

#### 4. Presentation Layer
- **`Program.cs`**: The entry point of the application, providing a user-friendly CLI loop and handling user interactions.

## 🧠 Engineering Concepts Demonstrated
- **Dependency Injection (DI) Principles:** Using interfaces to decouple the business logic from specific storage implementations.
- **Repository Pattern:** Abstracting data access logic to enhance testability and flexibility.
- **Encapsulation & Modularity:** High cohesion within modules and low coupling between layers.
- **Error Handling & Validation:** Ensuring application stability through robust input parsing and exception management.




   git clone https://github.com/Ghazaljeb/Second-Month-.NET-Project.git
   
