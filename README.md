# Counter Quote – Countertop Quotation Application

A full-stack web application that allows countertop businesses to create countertop layouts, configure materials and additional features, and calculate estimated quotation prices.

The application provides an interactive way to create countertop jobs and manage quotation details.

## Features

### Countertop Design
- Create rectangular countertop layouts.
- Design L-shaped countertops.
- Design U-shaped countertops.
- Visualize countertop geometry through an interactive preview.

### Quotation Management
- Configure countertop dimensions and geometry.
- Account for material and additional pricing factors.
- Calculate estimated countertop quotations.
- View quotation breakdowns.

### Job Management
- Create and save countertop jobs.
- View existing jobs.
- Retrieve individual job details.

## Technology Stack

| Layer | Technologies |
|---|---|
| Backend | ASP.NET Core 8, C# |
| Frontend | React, TypeScript, Vite |
| Database | SQLite, Entity Framework Core |
| API | REST API |
| Testing | xUnit |
| Containerization | Docker, Docker Compose |

## Application Screenshots

### L-Shaped Countertop
![L-shaped countertop quotation](screenshots/l-shape-quotation.png)

### Rectangular Countertop
![Rectangular countertop quotation](screenshots/rectangle-quotation.png)

### U-Shaped Countertop
![U-shaped countertop quotation](screenshots/u-shape-quotation.png)

## Project Structure

```text
counter-quote/
├── backend/
│   ├── CounterQuote.Api/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Migrations/
│   │   ├── Models/
│   │   └── Services/
│   └── CounterQuote.Api.Tests/
├── frontend/
│   └── src/
│       ├── components/
│       ├── pages/
│       └── api.ts
├── data/
├── screenshots/
├── docker-compose.yml
├── DEVELOPMENT.md
└── README.md
```

## Getting Started

### Prerequisites

- .NET SDK 8 or newer
- Node.js 20.19+ or 22.12+
- npm
- Docker (optional)

### Option 1: Run using Docker

From the project root:

```bash
docker compose up --build
```

### Option 2: Run without Docker

**Start the backend:**

```bash
cd backend/CounterQuote.Api
dotnet run
```

**Start the frontend in another terminal:**

```bash
cd frontend
npm install
npm run dev
```

Open the application:

http://localhost:5173

## Running Tests

From the project root:

```bash
dotnet test backend/CounterQuote.sln
```

## Backend Architecture

The backend follows a separation of responsibilities:

- **Controllers:** Handle HTTP requests and API responses.
- **Services:** Contain quotation calculation and geometry-related business logic.
- **Data:** Manages database access through Entity Framework Core.
- **Models:** Represent application entities.
- **DTOs:** Define API request data structures.

## Future Improvements

- Support for angled countertop layouts.
- Custom countertop shapes and bumpouts.
- More configurable material pricing.
- Detailed quotation exports.
- Improved validation and pricing configuration.

## Author

**Deepa Kunder**

Full-Stack .NET Developer

GitHub: https://github.com/DeepaDarkWeb

