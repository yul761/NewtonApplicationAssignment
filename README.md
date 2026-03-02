# Video Game Catalogue

Simple two-page catalogue app:
- Backend: ASP.NET Core Web API (.NET 8), EF Core 8 (SQL Server, Code First), layered architecture
- Frontend: Angular + Router + Bootstrap + ng-bootstrap

## Repo Layout
- `/backend/VideoGameCatalogue.Api`
- `/backend/VideoGameCatalogue.Tests`
- `/frontend/videogame-catalogue`

## Prerequisites
- .NET SDK 8.x (or newer SDK with .NET 8 targeting pack/runtime installed)
- SQL Server LocalDB (or SQL Server Express)
- Node.js + npm
  - For Angular latest (`21.2.0`), Node must be `^20.19.0` or `^22.12.0` or `>=24.0.0`
- Angular CLI (optional if using `npx`)

## Run Backend
From repo root:

```bash
dotnet restore ./backend/VideoGameCatalogue.Api
dotnet tool restore
dotnet ef database update --project ./backend/VideoGameCatalogue.Api --startup-project ./backend/VideoGameCatalogue.Api
dotnet run --project ./backend/VideoGameCatalogue.Api
```

API URLs:
- `http://localhost:5000`
- `https://localhost:5001`

Swagger (development): `http://localhost:5000/swagger`

## Run Tests
From repo root:

```bash
dotnet test ./backend/VideoGameCatalogue.Tests
```

## Run Frontend
From repo root:

```bash
cd ./frontend/videogame-catalogue
npm install
npx ng serve
```

If your local Node is older than required for Angular 21, run with a compatible Node runtime without changing global install:

```bash
npx -y node@22.12.0 ./node_modules/@angular/cli/bin/ng serve
```

Frontend URL:
- `http://localhost:4200`

Default API base URL:
- `http://localhost:5000` in [environment.ts](/d:/code/Newton/frontend/videogame-catalogue/src/environments/environment.ts)

## Troubleshooting
- LocalDB missing:
  - Update `ConnectionStrings:DefaultConnection` in [appsettings.json](/d:/code/Newton/backend/VideoGameCatalogue.Api/appsettings.json) to SQL Server Express, for example:
  - `Server=.\\SQLEXPRESS;Database=VideoGameCatalogueDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;`
- `dotnet-ef` missing:
  - `dotnet tool install --global dotnet-ef --version 8.*`
- Angular CLI says Node version is unsupported:
  - Upgrade Node to `22.12+` (or `20.19+`) and rerun `npm install`
  - Or run CLI commands via:
  - `npx -y node@22.12.0 ./node_modules/@angular/cli/bin/ng serve`

## Checklist Commands
Run in this exact order from repo root:

```bash
dotnet restore ./backend/VideoGameCatalogue.Api
dotnet restore ./backend/VideoGameCatalogue.Tests
dotnet tool restore
dotnet ef database update --project ./backend/VideoGameCatalogue.Api --startup-project ./backend/VideoGameCatalogue.Api
dotnet test ./backend/VideoGameCatalogue.Tests
dotnet run --project ./backend/VideoGameCatalogue.Api
```

In another terminal:

```bash
cd ./frontend/videogame-catalogue
npm install
npx ng serve
```
