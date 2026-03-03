# ── Build Stage ────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy csproj and restore (layer caching)
COPY PoliceMitraBlog/PoliceMitraBlog.csproj PoliceMitraBlog/
RUN dotnet restore PoliceMitraBlog/PoliceMitraBlog.csproj

# Copy everything and publish
COPY . .
WORKDIR /src/PoliceMitraBlog
RUN dotnet publish -c Release -o /app/publish --no-restore

# ── Runtime Stage ─────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS runtime
WORKDIR /app

# Create writable directories for SQLite, uploads, backups, keys
RUN mkdir -p /app/Data /app/wwwroot/uploads /app/Backups /app/DataProtection-Keys

COPY --from=build /app/publish .

# Render uses PORT environment variable
ENV ASPNETCORE_URLS=http://+:${PORT:-10000}
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 10000

ENTRYPOINT ["dotnet", "PoliceMitraBlog.dll"]
