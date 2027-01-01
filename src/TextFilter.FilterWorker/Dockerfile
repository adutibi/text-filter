FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY TextFilter.sln ./
COPY src/TextFilter.Core/TextFilter.Core.csproj src/TextFilter.Core/
COPY src/TextFilter.Contracts/TextFilter.Contracts.csproj src/TextFilter.Contracts/
COPY src/TextFilter.Messaging/TextFilter.Messaging.csproj src/TextFilter.Messaging/
COPY src/TextFilter.Orchestrator/TextFilter.Orchestrator.csproj src/TextFilter.Orchestrator/
COPY src/TextFilter.FilterWorker/TextFilter.FilterWorker.csproj src/TextFilter.FilterWorker/
COPY src/TextFilter.Logging/TextFilter.Logging.csproj src/TextFilter.Logging/
COPY src/TextFilter.Console/TextFilter.Console.csproj src/TextFilter.Console/
COPY SonarLint.xml ./
COPY .editorconfig ./
RUN dotnet restore src/TextFilter.FilterWorker/TextFilter.FilterWorker.csproj
COPY src/TextFilter.Core src/TextFilter.Core
COPY src/TextFilter.Contracts src/TextFilter.Contracts
COPY src/TextFilter.Messaging src/TextFilter.Messaging
COPY src/TextFilter.FilterWorker src/TextFilter.FilterWorker
RUN dotnet publish src/TextFilter.FilterWorker/TextFilter.FilterWorker.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "TextFilter.FilterWorker.dll"]
