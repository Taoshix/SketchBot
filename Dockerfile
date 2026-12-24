# syntax=docker/dockerfile:1.10

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build-env

WORKDIR /app
COPY . .
RUN dotnet restore SketchBot/SketchBot.csproj
RUN --mount=type=secret,id=sixlabors_license_key,target=/run/secrets/sixlabors.lic dotnet publish SketchBot/SketchBot.csproj -c Release -o /out -p:SixLaborsLicenseFile=/run/secrets/sixlabors.lic

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:11.0

# Copy application files
COPY --from=build-env /out .

CMD ["dotnet", "SketchBot.dll"]