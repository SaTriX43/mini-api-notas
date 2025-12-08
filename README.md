# 📝 Mini API de Notas — ASP.NET Core 8

API desarrollada con ASP.NET Core 8 para gestionar **Categorías** y **Notas**, implementando relaciones 1:N, DTOs, validaciones, arquitectura por capas, logging con Serilog y manejo global de errores.  
Este proyecto forma parte de un plan de práctica profesional para fortalecer habilidades de Backend .NET Junior.

---

## 🚀 Tecnologías utilizadas

- **ASP.NET Core 8 Web API**
- **Entity Framework Core 8**
- **SQL Server / SQLite**
- **Serilog (Console + File Sinks)**
- **DTOs (Data Transfer Objects)**
- **Result Pattern**
- **Swagger / OpenAPI**
- **Middleware personalizado**

---

## 📁 Estructura del Proyecto

📂 Mini API de Notas
├── Controllers/
│ ├── CategoriaController.cs
│ └── NotaController.cs
├── DALs/
│ ├── CategoriaRepositoryCarpeta/
│ └── NotaRepositoryCarpeta/
├── Services/
│ ├── CategoriaServiceCarpeta/
│ └── NotaServiceCarpeta/
├── Dtos/
│ ├── CategoriaDtosCarpeta/
│ └── NotaDtosCarpeta/
├── Models/
│ ├── Categoria.cs
│ ├── Nota.cs
│ ├── ApplicationDbContext.cs
│ └── Result.cs
├── Middlewares/
│ └── ManejadorErroresMiddleware.cs
├── Migrations/
├── logs/
├── Program.cs
└── appsettings.json

yaml
Copiar código

---

## 🧱 Arquitectura

La API sigue una arquitectura por capas clara y mantenible:

Controller → Service → Repository → DbContext → SQL Server

markdown
Copiar código

- **Controllers** → reciben requests y devuelven respuestas
- **Services** → manejan lógica de negocio, validaciones y mapeos
- **Repositories** → acceden a la base de datos usando EF Core
- **Models** → entidades del dominio
- **DTOs** → objetos de transferencia seguros
- **Middleware** → captura errores globales
- **Result Pattern** → respuestas consistentes

---

## 🧩 Funcionalidades principales

### ✔ Categorías
- Crear categoría  
- Obtener todas las categorías  
- Obtener categoría por ID  
- Actualizar categoría  
- Eliminar categoría  
- Obtener categoría con sus notas  

### ✔ Notas
- Crear nota dentro de una categoría  
- Listar todas las notas  
- Obtener nota por ID  
- Actualizar nota  
- Eliminar nota  

### ✔ Relación 1:N
- Una **Categoría** → muchas **Notas**  
- Configurada mediante EF Core con `OnModelCreating`  
- `Cascade Delete` habilitado  

---

## 🔗 Endpoints principales

### 🟦 Categorías

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/Categoria/obtener-categorias` | Listar todas las categorías |
| GET | `/api/Categoria/obtener-categoria/{id}` | Obtener categoría por ID |
| GET | `/api/Categoria/obtener-categoria-notas/{id}` | Categoría + notas |
| POST | `/api/Categoria/crear-categoria` | Crear categoría |
| PUT | `/api/Categoria/actualizar-categoria/{id}` | Actualizar categoría |
| DELETE | `/api/Categoria/eliminar-categoria/{id}` | Eliminar categoría |

### 🟩 Notas

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/Nota/obtener-notas` | Listar notas |
| GET | `/api/Nota/obtener-nota/{id}` | Obtener nota por ID |
| POST | `/api/Nota/crear-nota/{categoriaId}` | Crear nota |
| PUT | `/api/Nota/actualizar-nota/{id}` | Actualizar nota |
| DELETE | `/api/Nota/eliminar-nota/{id}` | Eliminar nota |

---

## 📘 Validaciones implementadas

### Categoría
- `Nombre` requerido  
- Máximo 100 caracteres  
- Normalización (`Trim`, `ToLower`)  
- Evitar duplicados  
- Validación de existencia antes de actualizar o eliminar  

### Nota
- `Titulo` requerido  
- Máximo 100 caracteres  
- Normalización  
- Verificación de duplicados  
- Control de contenido opcional (`string?`)  
- Verificación de categoría existente  

---

## 📊 Logging con Serilog

Configurado con sinks:

- Consola  
- Archivos rotativos diarios:
  - `info-.log`
  - `warning-.log`
  - `error-.log`

Los errores no manejados se registran automáticamente.

---

## 🐞 Manejo Global de Errores

Middleware personalizado:

```json
{
  "status": 500,
  "mensaje": "Ha ocurrido un error inesperado. Intente más tarde."
}
✔ Captura excepciones
✔ Devuelve JSON uniforme
✔ Registra error mediante Serilog

🛠 Base de Datos
La API usa SQL Server por defecto:

json
Copiar código
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=NotasApp;Trusted_Connection=True;Encrypt=False"
}
Se puede cambiar fácilmente a SQLite para pruebas.

🎯 Objetivo del Proyecto
Este proyecto es el Proyecto 1 del plan de 20 proyectos .NET orientado a construir un portafolio profesional.

Demuestra:

CRUD sólido

Relaciones EF Core

Validaciones reales

Arquitectura modular

Logging profesional

DTOs + Result Pattern

Buenas prácticas de desarrollo

Perfecto para un puesto Trainee / Junior Backend .NET.

👤 Autor
Santiago Gonzáles
Backend Developer (.NET) – Ecuador