# Run MechanicShop with Docker

## Prerequisites

- Docker Desktop installed and running
- Docker Compose v2 (`docker compose`)

Run the commands below from the repository root, where `compose.yaml` is located.

## Start the API

Build the image and start the API in the background:

```powershell
docker compose up --build -d api
```

Open the API at <http://localhost:5225>. The development Scalar UI is at
<http://localhost:5225/scalar/v1>.

The SQLite database is stored in the `mechanicshop-data` Docker volume and
survives container rebuilds and restarts.

## Run the tests

Build the test image and run all solution tests:

```powershell
docker compose --profile test run --build --rm tests
```

## View logs and stop the API

```powershell
docker compose logs -f api
docker compose down
```

`docker compose down` stops and removes the containers but keeps the database
volume. To also permanently remove the database and its data, run:

```powershell
docker compose down --volumes
```

The Compose setup uses the Development environment to enable the project's
development database initialization and API documentation. Do not expose this
development configuration publicly or use it as a production deployment.
