FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files and restore
COPY src/Domain/AppStoreAnalytics.Domain.csproj src/Domain/
COPY src/Application/AppStoreAnalytics.Application.csproj src/Application/
COPY src/Infrastructure/AppStoreAnalytics.Infrastructure.csproj src/Infrastructure/
COPY src/Web/AppStoreAnalytics.Web.csproj src/Web/
RUN dotnet restore src/Web/AppStoreAnalytics.Web.csproj

# Copy everything and build
COPY src/ src/
RUN dotnet publish src/Web/AppStoreAnalytics.Web.csproj -c Release -o /app/publish --no-restore

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AppStoreAnalytics.Web.dll"]
