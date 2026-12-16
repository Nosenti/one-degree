# syntax=docker/dockerfile:1
# Build context is the repository root (it needs Directory.*.props and global.json).

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

# 1. Restore first, from project files only, so this layer is cached until dependencies change.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/api/OneDegree.Domain/OneDegree.Domain.csproj src/api/OneDegree.Domain/
COPY src/api/OneDegree.Application/OneDegree.Application.csproj src/api/OneDegree.Application/
COPY src/api/OneDegree.Infrastructure/OneDegree.Infrastructure.csproj src/api/OneDegree.Infrastructure/
COPY src/api/OneDegree.Api/OneDegree.Api.csproj src/api/OneDegree.Api/
RUN dotnet restore src/api/OneDegree.Api/OneDegree.Api.csproj

# 2. Then copy sources and publish.
COPY src/api/ src/api/
RUN dotnet publish src/api/OneDegree.Api/OneDegree.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
# The aspnet image ships a non-root "app" user. Never run as root.
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "OneDegree.Api.dll"]
