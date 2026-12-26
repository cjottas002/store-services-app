FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /build
COPY ["src/StoreServices.Api.ShoppingCart/StoreServices.Api.ShoppingCart.csproj", "src/StoreServices.Api.ShoppingCart/"]
COPY ["src/StoreServices.Shared/StoreServices.Shared.csproj", "src/StoreServices.Shared/"]
RUN dotnet restore "src/StoreServices.Api.ShoppingCart/StoreServices.Api.ShoppingCart.csproj"
COPY src/ src/
RUN dotnet publish "src/StoreServices.Api.ShoppingCart/StoreServices.Api.ShoppingCart.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "StoreServices.Api.ShoppingCart.dll"]
