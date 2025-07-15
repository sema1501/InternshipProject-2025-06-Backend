# Multi-stage build for .NET 9.0 Web API
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000
EXPOSE 5001

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/InternshipBackend/InternshipBackend.csproj", "src/InternshipBackend/"]
RUN dotnet restore "src/InternshipBackend/InternshipBackend.csproj"

# Copy source code
COPY . .
WORKDIR "/src/src/InternshipBackend"

# Build the application
RUN dotnet build "InternshipBackend.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "InternshipBackend.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:5000;https://+:5001
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "InternshipBackend.dll"] 