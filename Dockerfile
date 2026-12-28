# TaskForge API — multi-stage build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/TaskForge.Api/TaskForge.Api.csproj src/TaskForge.Api/
RUN dotnet restore src/TaskForge.Api/TaskForge.Api.csproj
COPY src/ src/
RUN dotnet publish src/TaskForge.Api/TaskForge.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5080
EXPOSE 5080
ENTRYPOINT ["dotnet", "TaskForge.Api.dll"]
