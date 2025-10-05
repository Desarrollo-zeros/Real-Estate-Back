# ========================
# BUILD STAGE
# ========================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivos de proyecto
COPY ["src/RealEstate.Domain/RealEstate.Domain.csproj", "src/RealEstate.Domain/"]
COPY ["src/RealEstate.Application/RealEstate.Application.csproj", "src/RealEstate.Application/"]
COPY ["src/RealEstate.Infrastructure.Mongo/RealEstate.Infrastructure.Mongo.csproj", "src/RealEstate.Infrastructure.Mongo/"]
COPY ["src/RealEstate.Infrastructure.Shared/RealEstate.Infrastructure.Shared.csproj", "src/RealEstate.Infrastructure.Shared/"]
COPY ["src/RealEstate.API/RealEstate.API.csproj", "src/RealEstate.API/"]

# Restaurar dependencias
RUN dotnet restore "src/RealEstate.API/RealEstate.API.csproj"

# Copiar el resto del código fuente
COPY . .

# Compilar
WORKDIR "/src/src/RealEstate.API"
RUN dotnet build "RealEstate.API.csproj" -c Release -o /app/build

# ========================
# PUBLISH STAGE
# ========================
FROM build AS publish
RUN dotnet publish "RealEstate.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ========================
# RUNTIME STAGE
# ========================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Copiar aplicación publicada
COPY --from=publish /app/publish .

# Copiar el certificado HTTPS (desde la raíz del proyecto)
COPY ./https/aspnetapp.pfx /https/aspnetapp.pfx

# Establecer permisos para que Kestrel pueda leer el certificado
RUN chmod 644 /https/aspnetapp.pfx

# Variables de entorno para Kestrel
ENV ASPNETCORE_Kestrel__Certificates__Default__Password="MySecurePassword123"
ENV ASPNETCORE_Kestrel__Certificates__Default__Path="/https/aspnetapp.pfx"
ENV ASPNETCORE_URLS="http://+:8080;https://+:8081"

# Exponer puertos
EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "RealEstate.API.dll"]
