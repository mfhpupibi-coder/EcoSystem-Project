FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos .csproj y restaurar dependencias
COPY ["EcoSystem.API/EcoSystem.API.csproj", "EcoSystem.API/"]
COPY ["EcoSystem.Business/EcoSystem.Business.csproj", "EcoSystem.Business/"]
COPY ["EcoSystem.Data/EcoSystem.Data.csproj", "EcoSystem.Data/"]
RUN dotnet restore "EcoSystem.API/EcoSystem.API.csproj"

# Copiar el resto del código y compilar
COPY . .
WORKDIR "/src/EcoSystem.API"
RUN dotnet build "EcoSystem.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EcoSystem.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EcoSystem.API.dll"]