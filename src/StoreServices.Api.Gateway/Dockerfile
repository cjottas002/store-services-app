FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /build
COPY ["src/StoreServices.Api.Gateway/StoreServices.Api.Gateway.csproj", "src/StoreServices.Api.Gateway/"]
RUN dotnet restore "src/StoreServices.Api.Gateway/StoreServices.Api.Gateway.csproj"
COPY src/ src/
RUN dotnet publish "src/StoreServices.Api.Gateway/StoreServices.Api.Gateway.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "StoreServices.Api.Gateway.dll"]
