FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/EmployeeActivityTracker.Api/EmployeeActivityTracker.Api.csproj", "EmployeeActivityTracker.Api/"]
COPY ["src/EmployeeActivityTracker.Core/EmployeeActivityTracker.Core.csproj", "EmployeeActivityTracker.Core/"]
COPY ["src/EmployeeActivityTracker.Infrastructure/EmployeeActivityTracker.Infrastructure.csproj", "EmployeeActivityTracker.Infrastructure/"]
COPY ["src/EmployeeActivityTracker.Agent/EmployeeActivityTracker.Agent.csproj", "EmployeeActivityTracker.Agent/"]
RUN dotnet restore "EmployeeActivityTracker.Api/EmployeeActivityTracker.Api.csproj"
COPY . .
WORKDIR "/src/EmployeeActivityTracker.Api"
RUN dotnet build "EmployeeActivityTracker.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EmployeeActivityTracker.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EmployeeActivityTracker.Api.dll"]