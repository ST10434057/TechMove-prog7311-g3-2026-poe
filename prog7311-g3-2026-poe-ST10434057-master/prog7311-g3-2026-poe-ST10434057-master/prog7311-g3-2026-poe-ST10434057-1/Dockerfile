FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["prog7311-g3-2026-poe-ST10434057-1/prog7311-g3-2026-part2-ST10434057.csproj", "prog7311-g3-2026-poe-ST10434057-1/"]
RUN dotnet restore "prog7311-g3-2026-poe-ST10434057-1/prog7311-g3-2026-part2-ST10434057.csproj"
COPY . .
WORKDIR "/src/prog7311-g3-2026-poe-ST10434057-1"
RUN dotnet publish "prog7311-g3-2026-part2-ST10434057.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "prog7311-g3-2026-part2-ST10434057.dll"]