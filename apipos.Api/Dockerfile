FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dev
WORKDIR /src

ENV ASPNETCORE_URLS=http://0.0.0.0:8080

COPY apipos.Api/apipos.Api.csproj apipos.Api/
COPY apipos.Application/apipos.Application.csproj apipos.Application/
COPY apipos.Domain/apipos.Domain.csproj apipos.Domain/
COPY apipos.Infrastructure/apipos.Infrastructure.csproj apipos.Infrastructure/
COPY NuGet.Config ./
RUN dotnet restore apipos.Api/apipos.Api.csproj

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY apipos.Api/apipos.Api.csproj apipos.Api/
COPY apipos.Application/apipos.Application.csproj apipos.Application/
COPY apipos.Domain/apipos.Domain.csproj apipos.Domain/
COPY apipos.Infrastructure/apipos.Infrastructure.csproj apipos.Infrastructure/
COPY NuGet.Config ./
RUN dotnet restore apipos.Api/apipos.Api.csproj

COPY . .
WORKDIR /src/apipos.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "apipos.Api.dll"]
