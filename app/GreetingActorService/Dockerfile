FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ActorContracts/ActorContracts.csproj", "ActorContracts/"]
COPY ["GreetingActorService/GreetingActorService.csproj", "GreetingActorService/"]

RUN dotnet restore "GreetingActorService/GreetingActorService.csproj"

COPY . .
WORKDIR /src/GreetingActorService
RUN dotnet publish "GreetingActorService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GreetingActorService.dll"]