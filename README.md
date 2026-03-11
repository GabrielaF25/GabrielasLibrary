GabrielasLibrary & LibraryApi

Overview

This solution provides a robust library management system built with .NET 8. It consists of two main projects:
•	GabrielasLibrary: Core library containing entities, business logic, and data access.
•	LibraryApi: RESTful API exposing library operations for client applications.
Features
•	Book Management: Add, update, delete, and retrieve books.
•	Genre Filtering: Search books by genre.
•	Author & Title Search: Find books by author and title.
•	Borrow/Return: Manage book borrowing and returning.
•	Validation: FluentValidation ensures data integrity.
•	Unit Testing: NUnit-based tests for reliability.
Technologies
•	.NET 8
•	Entity Framework Core (InMemory)
•	AutoMapper
•	NUnit & Moq
•	FluentValidation
•	Swagger (via Swashbuckle)
•	Serilog Logging

Getting Started
Prerequisites
•	.NET 8 SDK
•	Visual Studio 2022
Build & Run
1.	Clone the repository
2.	Open in Visual Studio
3.	Restore NuGet packages
4.	Set LibraryApi as startup project
5.	Run the project
The API will launch and Swagger UI will be available for testing endpoints.
Running Tests
•	Set Library.UnitTests as the startup project.
•	Run tests using Test Explorer in Visual Studio.

Project Structure

GabrielasLibrary/
  Entities/
  Services/
  Repositories/
LibraryApi/
  DTO/
  Profiles/
  Services/
  ExceptionHandler/
Library.UnitTests/
