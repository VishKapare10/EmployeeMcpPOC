# Employee Management MCP Server
[![Employee MCP Server CI](https://github.com/VishKapare10/EmployeeMcpPOC/actions/workflows/dotnet.yml/badge.svg)](https://github.com/VishKapare10/EmployeeMcpPOC/actions/workflows/dotnet.yml)

A Model Context Protocol (MCP) Server built using **C# and .NET 10** that enables AI assistants such as GitHub Copilot to interact with employee management operations through MCP tools.

This project demonstrates how to build and integrate a custom MCP server with GitHub Copilot using Visual Studio 2026.

## Overview

The Employee Management MCP Server exposes employee CRUD operations as MCP tools. AI assistants can discover and invoke these tools to retrieve, create, update, and delete employee records.

The application currently uses an in-memory data store for demonstration purposes.

## Key Features

- Built with C# and .NET 10.
- Implements the Model Context Protocol (MCP).
- Uses standard input/output (stdio) transport.
- Integrates with GitHub Copilot in Visual Studio 2026.
- Provides five employee management tools.
- Supports employee CRUD operations.
- Uses dependency injection.
- Includes sample employee records.
- Can be tested using MCP Inspector.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application framework |
| ModelContextProtocol SDK | MCP server implementation |
| Microsoft.Extensions.Hosting | Application hosting and dependency injection |
| Visual Studio 2026 | Development environment |
| GitHub Copilot | AI assistant integration |
| MCP Inspector | MCP tool testing |
| Git & GitHub | Version control |

## Architecture

```text
             GitHub Copilot
          (Visual Studio 2026)
                   |
                   | MCP / stdio
                   |
           Employee MCP Server
                   |
             Employee Tools
                   |
            Employee Service
                   |
           In-Memory Data Store
                   |
             Employee Records
```

## Available MCP Tools

The server exposes the following five tools:

| Tool Name | Description |
|---|---|
| `get_all_employees` | Retrieves all employees |
| `get_employee_by_id` | Retrieves an employee using employee ID |
| `add_employee` | Adds a new employee |
| `update_employee` | Updates an existing employee |
| `delete_employee` | Deletes an employee using employee ID |

### Sample Employee Data

The application initializes with three sample employees:

| ID | Name | Department | Designation |
|---|---|---|---|
| 101 | Rahul Sharma | IT | Software Engineer |
| 102 | Priya Patil | HR | HR Manager |
| 103 | Amit Kulkarni | Finance | Finance Analyst |

## Project Structure

```text
EmployeeMcpPOC/
│
├── EmployeeMcpServer/
│   └── EmployeeMcpServer/
│       ├── Models/
│       │   └── Employee.cs
│       ├── Services/
│       │   └── EmployeeService.cs
│       ├── Tools/
│       │   └── EmployeeTools.cs
│       ├── Program.cs
│       └── EmployeeMcpServer.csproj
│
├── .mcp.json
├── EmployeeMcpServer.slnx
└── README.md
```

## Prerequisites

Before running the project, ensure you have:

- .NET 10 SDK
- Visual Studio 2026
- Git
- GitHub Copilot access in Visual Studio
- Node.js and pnpm (for running MCP Inspector)

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/VishKapare10/EmployeeMcpPOC.git
```

### 2. Navigate to the Project

```bash
cd EmployeeMcpPOC
```

### 3. Restore Dependencies

```bash
dotnet restore EmployeeMcpServer/EmployeeMcpServer/EmployeeMcpServer.csproj
```

### 4. Build the Project

```bash
dotnet build EmployeeMcpServer/EmployeeMcpServer/EmployeeMcpServer.csproj
```

### 5. Run the MCP Server

```bash
dotnet run --project EmployeeMcpServer/EmployeeMcpServer/EmployeeMcpServer.csproj -p:SelfContained=false -p:UseAppHost=false
```

The server communicates through standard input/output (stdio). It is intended to be launched by an MCP-compatible client.

## GitHub Copilot Integration

The solution includes an `.mcp.json` configuration file in the repository root.

Example configuration:

```json
{
  "servers": {
    "EmployeeMcpServer": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "EmployeeMcpServer/EmployeeMcpServer/EmployeeMcpServer.csproj",
        "--no-launch-profile",
        "-p:SelfContained=false",
        "-p:UseAppHost=false"
      ]
    }
  }
}
```

To connect:

1. Open the solution in Visual Studio 2026.
2. Open GitHub Copilot Chat.
3. Select Agent mode.
4. Open the Tools section.
5. Enable `EmployeeMcpServer`.
6. Ask Copilot to invoke the employee management tools.

## Testing with MCP Inspector

The MCP server can also be tested using MCP Inspector.

Launch the Inspector:

```bash
pnpm.cmd dlx @modelcontextprotocol/inspector@1.0.7
```

Configure the server:

- Command: `dotnet`
- Arguments:
  - `run`
  - `-p:SelfContained=false`
  - `-p:UseAppHost=false`
- Working Directory: `EmployeeMcpServer/EmployeeMcpServer`

Use the Inspector to discover and test all five MCP tools.

## Current Limitations

- Employee records are stored in memory.
- Data resets when the MCP server process restarts.
- No database persistence is currently implemented.
- Authentication and authorization are not yet implemented.

## Future Enhancements

- Integrate SQL Server.
- Implement Entity Framework Core.
- Add input validation and centralized exception handling.
- Implement logging and monitoring.
- Add unit testing using xUnit.
- Introduce authentication and authorization.
- Explore Azure deployment options.

## Learning Objectives

This project demonstrates practical experience with:

- Building MCP servers using .NET.
- Exposing application functionality as MCP tools.
- Integrating custom MCP servers with AI assistants.
- Using stdio transport.
- Implementing dependency injection.
- Testing MCP tools using MCP Inspector.

## Author

**Vishwambhar Dinkar Kapare**

.NET Full Stack Developer | C# | .NET | ASP.NET Core | Azure | MCP

GitHub: [VishKapare10](https://github.com/VishKapare10)

Project Repository: [EmployeeMcpPOC](https://github.com/VishKapare10/EmployeeMcpPOC)

---

*This project is developed for learning and demonstrating MCP server development and AI assistant integration using the .NET ecosystem.*