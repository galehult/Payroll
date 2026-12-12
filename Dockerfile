
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files
COPY ["backend/PayrollCalculator.API/PayrollCalculator.API.csproj", "backend/PayrollCalculator.API/"]
COPY ["backend/PayrollCalculator.Core/PayrollCalculator.Core.csproj", "backend/PayrollCalculator.Core/"]

# Restore dependencies
RUN dotnet restore "backend/PayrollCalculator.API/PayrollCalculator.API.csproj"

# Copy backend source code
COPY backend/ ./backend/

# Publish API
WORKDIR /src/backend/PayrollCalculator.API
RUN dotnet publish "PayrollCalculator.API.csproj" -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

# Render's default web service port
EXPOSE 10000

# Listen on Render's assigned port
ENTRYPOINT ["sh", "-c", "dotnet PayrollCalculator.API.dll --urls http://0.0.0.0:${PORT:-10000}"]
