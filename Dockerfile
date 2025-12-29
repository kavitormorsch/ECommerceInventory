FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8000
ENV ASPNETCORE_URLS=http://+:8000

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ECommerceInventory.csproj", "./"]
RUN dotnet restore "ECommerceInventory.csproj"
COPY ["appsettings.json", "./"]
COPY ["appsettings.Development.json", "./"]
COPY . .
RUN dotnet user-jwts create --name UserAdmin --scope "product_deletion" --role "admin" --role "user" --scope "basic_permissions" > /src/meu_token.txt
WORKDIR "/src/"
RUN dotnet build "./ECommerceInventory.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ECommerceInventory.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=true

FROM base AS final
WORKDIR /app
COPY ["efbundle", "./"]
COPY --from=publish /src/appsettings.json .
COPY --from=publish /src/appsettings.Development.json .
COPY --from=publish --chown=$APP_UID /app/publish .
COPY --from=build --chown=$APP_UID /root/.microsoft /home/app/.microsoft
COPY --from=build --chown=$APP_UID /src/meu_token.txt .



