FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Wiremit.sln ./
COPY Wiremit.Api/Wiremit.Api.csproj Wiremit.Api/
COPY Wiremit.Web/Wiremit.Web.csproj Wiremit.Web/
COPY Wiremit.Tests/Wiremit.Tests.csproj Wiremit.Tests/
RUN dotnet restore Wiremit.sln

COPY . .
RUN dotnet publish Wiremit.Api/Wiremit.Api.csproj -c Release -o /app/api /p:UseAppHost=false
RUN dotnet publish Wiremit.Web/Wiremit.Web.csproj -c Release -o /app/web /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/data

COPY --from=build /app/api /app/api
COPY --from=build /app/web /app/web

# Start both API (8080) and Web (8081) in the same container
RUN printf '#!/usr/bin/env sh\nset -e\ndotnet /app/api/Wiremit.Api.dll &\nAPI_PID=$!\ndotnet /app/web/Wiremit.Web.dll &\nWEB_PID=$!\nwait -n $API_PID $WEB_PID\nexit $?\n' > /app/start.sh \
    && chmod +x /app/start.sh

ENV ASPNETCORE_ENVIRONMENT=Production
ENV API_URLS=http://+:8080
ENV WEB_URLS=http://+:8081
ENV ApiBaseUrl=http://localhost:8080
ENV DB_PATH=/app/data/wiremit.db
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/wiremit.db"

EXPOSE 8080 8081

CMD ["/app/start.sh"]