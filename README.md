# AIReactRealTimeTasks

A shared task list with live updates. Users can sign up, log in, add tasks, claim them, and mark them done. Built with ASP.NET Core 10, Entity Framework Core, SQL Server, React, Vite, SignalR over WebSockets, and Serilog.

## Requirements

- .NET 10 SDK
- Node.js 20 or later
- SQL Server Express or another SQL Server instance

The database connection string is configured in `AIReactRealTimeTasks.Web/appsettings.json`.

## Setup

Run these commands from the repository root:

```bash
dotnet restore
dotnet ef database update --project AIReactRealTimeTasks.Data
cd AIReactRealTimeTasks.Web/ClientApp
npm install
```

The repository already includes an initial migration. The database update command applies it to your configured SQL Server database.

## Run

From the repository root:

```bash
dotnet run --project AIReactRealTimeTasks.Web --urls http://localhost:5109
```

In Development, the backend starts the Vite development server automatically. Open [http://localhost:3000](http://localhost:3000) in your browser.

## Logging

Serilog writes to the console and to daily log files in `AIReactRealTimeTasks.Web/logs/`, retaining the most recent 14 files. Log levels are configured under the `Serilog` section in `AIReactRealTimeTasks.Web/appsettings.json`.

Unhandled server errors are logged with the HTTP method, path, request body, and exception details. Password, token, and secret fields in JSON request bodies are redacted. Clients receive a generic error response.

## Build and verify

There are no automated tests. From the repository root, build the backend and frontend:

```bash
dotnet build AIReactRealTimeTasks.Web
cd AIReactRealTimeTasks.Web/ClientApp
npm run build
```

For a manual real-time check, open two browser sessions and sign in with separate accounts. Add a task in one session, then claim and complete it in the other. Confirm the updates appear in both sessions.
