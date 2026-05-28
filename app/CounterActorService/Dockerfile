FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ActorContracts/ActorContracts.csproj", "ActorContracts/"]
COPY ["CounterActorService/CounterActorService.csproj", "CounterActorService/"]

RUN dotnet restore "CounterActorService/CounterActorService.csproj"

COPY . .
WORKDIR /src/CounterActorService
RUN dotnet publish "CounterActorService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CounterActorService.dll"]