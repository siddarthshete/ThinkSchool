# ThinkSchool Refactoring Assignment

![CI](https://github.com/siddarthshete/ThinkSchool/tree/main/day-1/Order_API/github/workflows/ci.yml/badge.svg)

This repository contains the refactored **Order API** project, completed as part of the ThinkSchool refactoring assignment.

## Project Overview
The original project featured a monolithic `OrderController` (a "god method") with numerous code smells, including tight coupling, synchronous blocking database calls, and lack of test coverage.

### Key Improvements (Refactoring)
- **Clean/Onion Architecture**: Implemented separation of concerns by introducing Controller, Service, and Repository layers.
- **Async/Await**: Replaced all synchronous Entity Framework calls with asynchronous, non-blocking equivalents (using `CancellationToken` support).
- **Robust Error Handling**: Removed empty catch blocks and implemented proper exception handling.
- **Test Coverage**: Added comprehensive unit tests (xUnit + Moq) and an integration test (WebApplicationFactory).

## Setup
1. Clone this repository.
2. Ensure you have the .NET 10.0 SDK installed.
3. Navigate to the project root and run tests:
   ```bash
   dotnet test
   ```

## Acknowledgments
This project was refactored using Claude Code.
