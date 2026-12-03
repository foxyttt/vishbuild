FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["FileAnalysisService/FileAnalysisService.Models/FileAnalysisService.Models.csproj", "FileAnalysisService/FileAnalysisService.Models/"]
COPY ["FileAnalysisService/FileAnalysisService.Infrastructure/FileAnalysisService.Infrastructure.csproj", "FileAnalysisService/FileAnalysisService.Infrastructure/"]
COPY ["FileAnalysisService/FileAnalysisService.UseCases/FileAnalysisService.UseCases.csproj", "FileAnalysisService/FileAnalysisService.UseCases/"]
COPY ["FileAnalysisService/FileAnalysisService.Presentation/FileAnalysisService.Presentation.csproj", "FileAnalysisService/FileAnalysisService.Presentation/"]
COPY ["FileAnalysisService/FileAnalysisService.Host/FileAnalysisService.Host.csproj", "FileAnalysisService/FileAnalysisService.Host/"]

RUN dotnet restore "FileAnalysisService/FileAnalysisService.Host/FileAnalysisService.Host.csproj"

COPY . .

WORKDIR "/src/FileAnalysisService/FileAnalysisService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileAnalysisService.Host.dll"]