You’re right—the README should reflect how you actually run it. Here’s an updated version with `dotnet watch run` from the Web project folder and the Vite frontend starting automatically:

# AIReactRealTimeTasks

A shared task list with live updates. Users can sign up, log in, add tasks, claim them, and mark them done. Built with ASP.NET Core, Entity Framework Core, SQL Server, React, Vite, SignalR, and Serilog.

## Requirements

- .NET SDK compatible with the project
- Node.js and npm
- SQL Server Express or another configured SQL Server instance

The database connection string is in `AIReactRealTimeTasks.Web/appsettings.json`.

## Setup

From the repository root, restore the .NET dependencies and apply the existing database migrations:

```bash
dotnet restore
dotnet ef database update --project AIReactRealTimeTasks.Data
```

Install the frontend dependencies:

```bash
cd AIReactRealTimeTasks.Web/ClientApp
npm install
```

## Run

From the Web project folder, start the app in watch mode:

```bash
cd AIReactRealTimeTasks.Web
dotnet watch run
```

In Development, the Web project starts the Vite development server automatically. Open [http://localhost:3000](http://localhost:3000).

## Logging

Serilog writes to the console and to daily files in `AIReactRealTimeTasks.Web/logs/`, keeping up to 14 files. Log levels are configured under the `Serilog` section in `AIReactRealTimeTasks.Web/appsettings.json`.

Unhandled server errors are logged with the HTTP method, path, request body, and exception details. Password, token, and secret fields in JSON request bodies are redacted. Clients receive a generic error response.

## Build and verify

There are no automated tests. From the repository root, build the backend and frontend:

```bash
dotnet build AIReactRealTimeTasks.Web
cd AIReactRealTimeTasks.Web/ClientApp
npm run build
```

For a manual real-time check, open two browser sessions and sign in with separate accounts. Add a task in one session, then claim or complete it in the other. Confirm the updates appear in both sessions.
