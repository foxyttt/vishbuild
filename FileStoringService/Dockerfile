FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["FileStoringService/FileStoringService.Models/FileStoringService.Models.csproj", "FileStoringService/FileStoringService.Models/"]
COPY ["FileStoringService/FileStoringService.Infrastructure/FileStoringService.Infrastructure.csproj", "FileStoringService/FileStoringService.Infrastructure/"]
COPY ["FileStoringService/FileStoringService.UseCases/FileStoringService.UseCases.csproj", "FileStoringService/FileStoringService.UseCases/"]
COPY ["FileStoringService/FileStoringService.Presentation/FileStoringService.Presentation.csproj", "FileStoringService/FileStoringService.Presentation/"]
COPY ["FileStoringService/FileStoringService.Host/FileStoringService.Host.csproj", "FileStoringService/FileStoringService.Host/"]

RUN dotnet restore "FileStoringService/FileStoringService.Host/FileStoringService.Host.csproj"

COPY . .

WORKDIR "/src/FileStoringService/FileStoringService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileStoringService.Host.dll"]