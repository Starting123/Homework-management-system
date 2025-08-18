# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and restore as distinct layers
COPY Outlier_Backend.sln ./
COPY Outlier.Api/Outlier.Api.csproj Outlier.Api/
COPY Outlier.Application/Outlier.Application.csproj Outlier.Application/
RUN dotnet restore

# Copy everything else and build
COPY Outlier.Api/ Outlier.Api/
COPY Outlier.Application/ Outlier.Application/
WORKDIR /src/Outlier.Api
RUN dotnet publish -c Release -o /app/publish

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
ENV ASPNETCORE_URLS=http://0.0.0.0:5000
ENTRYPOINT ["dotnet", "Outlier.Api.dll"]