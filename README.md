# AIReactRealTimeTasks

A shared task list with live updates. Sign up, log in, add tasks, claim them and mark them done.
Built with ASP.NET Core 9, EF Core (SQL Server), React/Vite, SignalR over WebSockets and Serilog.

## Setup
Needs the .NET 9 SDK, Node 20+ and SQL Server Express. The connection string is in `AIReactRealTimeTasks.Web/appsettings.json`.

    dotnet tool install --global dotnet-ef --version 9.0.14
    dotnet restore
    dotnet ef migrations add Initial --project AIReactRealTimeTasks.Data
    dotnet ef database update --project AIReactRealTimeTasks.Data
    cd AIReactRealTimeTasks.Web/ClientApp
    npm install

## Logging
Serilog writes to the console and to daily files in `AIReactRealTimeTasks.Web/logs/` (14 files kept). Change levels under `Serilog` in appsettings.json.

## Run
    dotnet run --project AIReactRealTimeTasks.Web --urls http://localhost:5109

In Development this also starts Vite. Open http://localhost:3000. If you already have a launch profile on 5109, use it instead.

## Test
There are no automated tests. Run `npm run build` and `dotnet build`, then open two different browsers with two accounts:
add a task, claim it in one and check the other updates, then finish it.
