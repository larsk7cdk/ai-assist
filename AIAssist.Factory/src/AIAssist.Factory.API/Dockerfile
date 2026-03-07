# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution and project files
COPY ["AIAssist.Factory/src/AIAssist.Factory.API/AIAssist.Factory.API.csproj", "AIAssist.Factory/src/AIAssist.Factory.API/"]
COPY ["AIAssist.Factory/src/AIAssist.Factory.Application/AIAssist.Factory.Application.csproj", "AIAssist.Factory/src/AIAssist.Factory.Application/"]
COPY ["AIAssist.Factory/src/AIAssist.Factory.Domain/AIAssist.Factory.Domain.csproj", "AIAssist.Factory/src/AIAssist.Factory.Domain/"]
COPY ["AIAssist.Factory/src/AIAssist.Factory.Infrastructure/AIAssist.Factory.Infrastructure.csproj", "AIAssist.Factory/src/AIAssist.Factory.Infrastructure/"]
COPY ["AIAssist.Factory/src/AIAssist.Factory.Persistence/AIAssist.Factory.Persistence.csproj", "AIAssist.Factory/src/AIAssist.Factory.Persistence/"]
COPY ["AIAssist.Shared/src/AIAssist.ServiceDefaults/AIAssist.ServiceDefaults.csproj", "AIAssist.Shared/src/AIAssist.ServiceDefaults/"]
COPY ["AIAssist.Shared/src/AIAssist.Shared.API/AIAssist.Shared.API.csproj", "AIAssist.Shared/src/AIAssist.Shared.API/"]
COPY ["AIAssist.Shared/src/AIAssist.Shared.Application/AIAssist.Shared.Application.csproj", "AIAssist.Shared/src/AIAssist.Shared.Application/"]
COPY ["AIAssist.Shared/src/AIAssist.Shared.Domain/AIAssist.Shared.Domain.csproj", "AIAssist.Shared/src/AIAssist.Shared.Domain/"]
COPY ["AIAssist.Shared/src/AIAssist.Shared.Infrastructure/AIAssist.Shared.Infrastructure.csproj", "AIAssist.Shared/src/AIAssist.Shared.Infrastructure/"]
COPY ["AIAssist.Shared/src/AIAssist.Shared.Persistence/AIAssist.Shared.Persistence.csproj", "AIAssist.Shared/src/AIAssist.Shared.Persistence/"]
COPY ["AIAssist.Shared/src/AIAssist.Shared/AIAssist.Shared.csproj", "AIAssist.Shared/src/AIAssist.Shared/"]

# Restore dependencies
RUN dotnet restore "AIAssist.Factory/src/AIAssist.Factory.API/AIAssist.Factory.API.csproj"

# Copy all source files
COPY . .

# Build the project
WORKDIR "/src/AIAssist.Factory/src/AIAssist.Factory.API"
RUN dotnet build "AIAssist.Factory.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "AIAssist.Factory.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create a non-root user
RUN groupadd -r -g 1001 appuser \
    && useradd -r -u 1001 -g appuser appuser

# Create Logs directory and set permissions
RUN mkdir -p /app/Logs && chown -R appuser:appuser /app/Logs

# Copy published files
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 5000

# Set environment variables
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

# Switch to non-root user
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl --fail http://localhost:5000/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "AIAssist.Factory.API.dll"]
