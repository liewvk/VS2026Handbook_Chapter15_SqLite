# Visual Studio Handbook — Chapter 15: SQLite

A simple C# console application demonstrating how to use SQLite with the `Microsoft.Data.Sqlite` package in .NET 10.

## Features

- Opens or creates a SQLite database file named `store.db`
- Creates an `items` table if it does not already exist
- Inserts a sample row for a `Notebook`
- Uses parameters to safely insert values

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026 or another compatible C# development environment

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/liewvk/VS2026Handbook_Chapter15_SqLite.git
   cd VS2026Handbook_Chapter15_SqLite
   ```

2. Restore dependencies and run the application:

   ```bash
   dotnet run
   ```

3. The program will create `store.db` in the application's working directory and print:

   ```text
   Database updated
   ```

## Project Structure

- `Program.cs` — Opens SQLite, creates the table, and inserts sample data.
- `VS2026Handbook_Chapter15_SqLite.csproj` — .NET project configuration and SQLite package reference.
- `VS2026Handbook_Chapter15_SqLite.slnx` — Visual Studio solution file.

## Package

This project uses [`Microsoft.Data.Sqlite`](https://www.nuget.org/packages/Microsoft.Data.Sqlite) version `11.0.0`.
