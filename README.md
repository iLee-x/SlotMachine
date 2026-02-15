# Slot Machine API

A .NET 10 Web API for a slot machine game with MongoDB backend. Features include spinning reels with configurable grid dimensions, win calculation based on consecutive symbols, and player balance management.

## Tech Stack

- **.NET 10** Web API
- **MongoDB** for data persistence
- **xUnit** + **Moq** for unit testing
- **Swagger/OpenAPI** for API documentation

## Features

- Configurable slot machine grid (width x height)
- Win calculation based on horizontal and diagonal zig-zag lines
- Atomic balance operations for concurrent request handling
- Live reconfiguration without restart
- Comprehensive unit test coverage

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MongoDB](https://www.mongodb.com/try/download/community) running on `localhost:27017`

```bash
# Start MongoDB with Docker (optional)
docker run -d -p 27017:27017 --name mongodb mongo:7.0
```

## Getting Started

```bash
# Clone the repository
git clone https://github.com/yourusername/SlotMachineApi.git
cd SlotMachineApi

# Restore dependencies
dotnet restore

# Run the API
dotnet run --project SlotMachineApi
```

The API will start at `http://localhost:5050`. Visit `http://localhost:5050/swagger` for interactive documentation.

## API Endpoints

### Spin

```http
POST /api/slotmachine/spin
Content-Type: application/json

{
  "playerId": "player1",
  "bet": 10.0
}
```

**Response:**

```json
{
  "resultMatrix": [[3,2,1],[3,3,2],[3,2,3],[4,3,3],[5,3,3]],
  "winAmount": 270.0,
  "balance": 360.0
}
```

### Update Balance

```http
POST /api/slotmachine/updatebalance
Content-Type: application/json

{
  "playerId": "player1",
  "amount": 100.0
}
```

### Get Config

```http
GET /api/slotmachine/config
```

### Update Config

```http
PUT /api/slotmachine/config
Content-Type: application/json

{
  "width": 5,
  "height": 3
}
```

### Create Player

```http
POST /api/slotmachine/createplayer
Content-Type: application/json

{
  "playerId": "player1",
  "amount": 1000.0
}
```

### Get Player

```http
GET /api/slotmachine/player/{playerId}
```

## Win Calculation Logic

### Win Lines

The game evaluates two types of win lines:

1. **Horizontal Lines**: Straight across each row
2. **Diagonal Zig-Zag Lines**: Starting from each row, alternating direction when hitting top/bottom boundaries

Example for a 5x3 grid, diagonal starting at row 0:

```
(0,0) → (1,1) → (2,2) → (3,1) → (4,0)
```

### Win Calculation

For each win line:

1. Count consecutive matching symbols from the start
2. If 3+ consecutive matches: **win = sum of symbols × bet**
3. Total win = sum of all line wins

**Example:**

- Line: `[3,3,3,4,5]` → 3 consecutive 3s → win = (3+3+3) × bet = 9 × bet

## Project Structure

```
SlotMachineApi/
├── SlotMachineApi/
│   ├── Controllers/
│   │   └── SlotMachineController.cs
│   ├── Services/
│   │   ├── ISlotMachineService.cs
│   │   ├── SlotMachineService.cs
│   │   ├── IPlayerService.cs
│   │   └── PlayerService.cs
│   ├── Models/
│   │   ├── Player.cs
│   │   ├── GameConfig.cs
│   │   └── ...
│   ├── Repositories/
│   │   ├── IPlayerRepository.cs
│   │   ├── PlayerRepository.cs
│   │   └── ...
│   ├── Helpers/
│   │   └── WinCalculator.cs
│   └── Program.cs
├── SlotMachineApi.Tests/
│   ├── Helpers/
│   │   └── WinCalculatorTests.cs
│   ├── Services/
│   │   └── ...
│   └── Controllers/
│       └── ...
└── SlotMachineApi.sln
```

## Running Tests

```bash
dotnet test
```

## Configuration

MongoDB connection settings in `appsettings.json`:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "SlotMachineDb"
  }
}
```

## Database Seeding

On startup, the application automatically creates:

- Default player `"player1"` with balance `1000.0`
- Default game config with `width: 5`, `height: 3`

## Concurrency Handling

The API uses MongoDB's atomic operations (`FindOneAndUpdateAsync` with `$inc`) to handle concurrent requests safely:

- Bet deduction uses a filter to ensure sufficient balance
- No race conditions between simultaneous spins or balance updates
