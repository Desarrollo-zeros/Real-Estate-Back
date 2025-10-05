# 🐳 Backend - Docker Setup

## Servicios Incluidos

Este `docker-compose.yml` incluye:

- **MongoDB**: Base de datos (puerto 27017)
- **Mongo Express**: UI de administración (puerto 8082)
- **API (.NET 9)**: Backend REST API (puertos 5000/5001)

## 🚀 Inicio Rápido

### **1. Levantar todos los servicios**

```bash
# Desde la carpeta /back
docker-compose up -d --build
```

### **2. Ver logs**

```bash
docker-compose logs -f api
docker-compose logs -f mongodb
```

### **3. Detener servicios**

```bash
docker-compose down
```

## 📋 Acceso a Servicios

| Servicio | URL | Credenciales |
|----------|-----|--------------|
| **API** | http://localhost:5000 | - |
| **API HTTPS** | https://localhost:5001 | - |
| **Swagger** | http://localhost:5000/swagger | - |
| **MongoDB** | mongodb://localhost:27017 | admin/admin123 |
| **Mongo Express** | http://localhost:8082 | admin/admin123 |

## 🛠️ Comandos Útiles

```bash
# Rebuild solo la API
docker-compose up -d --build api

# Ver logs en tiempo real
docker-compose logs -f

# Ejecutar comandos en el contenedor
docker exec -it realestate-api bash

# Ver estado
docker-compose ps

# Limpiar todo
docker-compose down -v
```

## 🔧 Configuración

### Variables de Entorno

Las variables están configuradas en el `docker-compose.yml`:

- `ASPNETCORE_ENVIRONMENT`: Development
- `ConnectionStrings__MongoDb`: Conexión a MongoDB
- `JwtSettings__*`: Configuración JWT
- `FileStorage__*`: Almacenamiento de archivos

### Volúmenes

- `./uploads`: Archivos subidos
- `./https`: Certificados SSL
- `mongodb_data`: Datos de MongoDB

## 📦 Desarrollo

Para desarrollo local sin Docker:

```bash
# Instalar dependencias
dotnet restore

# Ejecutar
dotnet run --project src/RealEstate.API
```

## 🐛 Troubleshooting

### La API no puede conectar a MongoDB

Verifica que MongoDB esté corriendo:
```bash
docker-compose ps mongodb
```

### Error de certificado SSL

Regenera el certificado:
```bash
./scripts/generate-cert.ps1
```

### Limpiar y reiniciar

```bash
docker-compose down -v
docker-compose up -d --build
```
