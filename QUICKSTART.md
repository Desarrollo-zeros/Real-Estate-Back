# Quick Start Guide

Get the Real Estate API running in 5 minutes!

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (running)

## Steps

### 1. Start MongoDB

```bash
docker-compose up -d mongodb mongo-express
```

Wait ~5 seconds for MongoDB to initialize.

### 2. Run the API

```bash
cd src/RealEstate.API
dotnet run
```

The API starts at: **http://localhost:5000**

### 3. Open Swagger UI

Navigate to: **http://localhost:5000**

### 4. Generate a Test Token

Click **Try it out** on `/api/v1/auth/token`:

```json
{
  "userId": "test-user",
  "username": "testuser",
  "role": "Admin"
}
```

Click **Execute**. Copy the `token` from the response.

### 5. Authorize

1. Click the **Authorize** button (top right)
2. Enter: `Bearer <paste-your-token-here>`
3. Click **Authorize**

### 6. Try the API

Now you can execute any endpoint! Try:

**GET /api/v1/properties** - Get all properties (will be empty initially)

## What's Next?

### Create Sample Data

You'll need to create owners first, then properties:

1. **Create an Owner** (not implemented in current endpoints, but you can add via MongoDB directly)
2. **Create a Property** using POST `/api/v1/properties`

### Access MongoDB UI

- **Mongo Express**: http://localhost:8081
- Username: `admin`
- Password: `admin123`

### Explore the Code

- **Domain**: `src/RealEstate.Domain/Entities/`
- **Handlers**: `src/RealEstate.Application/Properties/`
- **Controllers**: `src/RealEstate.API/Controllers/`

### Run Tests

```bash
dotnet test
```

## Common Issues

### "Docker is not running"

Start Docker Desktop and wait for it to fully initialize.

### "Port 5000 already in use"

Change the port in `src/RealEstate.API/Properties/launchSettings.json`

### "MongoDB connection failed"

Ensure MongoDB container is running:
```bash
docker ps
```

You should see `realestate-mongodb` in the list.

## Full Documentation

- [README.md](README.md) - Complete documentation
- [ARCHITECTURE.md](ARCHITECTURE.md) - Architecture details
- [EXAMPLES.md](EXAMPLES.md) - API usage examples

---

**Happy coding! 🚀**
