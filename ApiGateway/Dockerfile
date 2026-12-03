FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ApiGateway/ApiGateway.Models/ApiGateway.Models.csproj", "ApiGateway/ApiGateway.Models/"]
COPY ["ApiGateway/ApiGateway.Infrastructure/ApiGateway.Infrastructure.csproj", "ApiGateway/ApiGateway.Infrastructure/"]
COPY ["ApiGateway/ApiGateway.UseCases/ApiGateway.UseCases.csproj", "ApiGateway/ApiGateway.UseCases/"]
COPY ["ApiGateway/ApiGateway.Presentation/ApiGateway.Presentation.csproj", "ApiGateway/ApiGateway.Presentation/"]
COPY ["ApiGateway/ApiGateway.Host/ApiGateway.Host.csproj", "ApiGateway/ApiGateway.Host/"]

RUN dotnet restore "ApiGateway/ApiGateway.Host/ApiGateway.Host.csproj"

COPY . .

WORKDIR "/src/ApiGateway/ApiGateway.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "ApiGateway.Host.dll"]