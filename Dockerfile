FROM mcr.microsoft.com/dotnet/sdk:10.0 AS restore
WORKDIR /src
COPY . .
RUN dotnet restore "MechanicShop.slnx"

FROM restore AS test
ENTRYPOINT ["dotnet", "test", "MechanicShop.slnx", "--no-restore"]

FROM restore AS publish
RUN dotnet publish "src/MechanicShop.Api/MechanicShop.Api.csproj" \
    --no-restore \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .
RUN mkdir -p /app/Data && chown -R $APP_UID:$APP_UID /app/Data
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MechanicShop.Api.dll"]
