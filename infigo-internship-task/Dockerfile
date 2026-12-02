FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["infigo-internship-task/infigo-internship-task.csproj", "infigo-internship-task/"]
RUN dotnet restore "infigo-internship-task/infigo-internship-task.csproj"
COPY . .
WORKDIR "/src/infigo-internship-task"
RUN dotnet build "./infigo-internship-task.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./infigo-internship-task.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "infigo-internship-task.dll"]
