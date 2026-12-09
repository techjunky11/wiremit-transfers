FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Wiremit.sln ./
COPY src/Wiremit.Api/Wiremit.Api.csproj src/Wiremit.Api/
COPY src/Wiremit.Tests/Wiremit.Tests.csproj src/Wiremit.Tests/
RUN dotnet restore Wiremit.sln

COPY . .
RUN dotnet publish src/Wiremit.Api/Wiremit.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/data

ENV ASPNETCORE_URLS=http://+:8080
ENV DB_PATH=/app/data/wiremit.db

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Wiremit.Api.dll"]