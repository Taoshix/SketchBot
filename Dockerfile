# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build-env

WORKDIR /app
COPY . .
RUN dotnet restore SketchBot/SketchBot.csproj
RUN dotnet publish SketchBot/SketchBot.csproj -c Release -o /out

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:11.0

# Copy application files
COPY --from=build-env /out .

CMD ["dotnet", "SketchBot.dll"]