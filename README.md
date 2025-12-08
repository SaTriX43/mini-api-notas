# 📝 Mini API de Notas (ASP.NET Core 8)

Esta es una API sencilla para gestionar **Categorías** y **Notas**, desarrollada con buenas prácticas de arquitectura, Entity Framework Core, logging profesional con Serilog y manejo global de errores mediante middleware personalizado.

> Proyecto creado con propósito educativo para fortalecer bases de Backend .NET.

---

## 🚀 Tecnologías utilizadas

- **ASP.NET Core 8 Web API**
- **Entity Framework Core 8**
- **SQL Server**
- **Serilog** (Console + File Sinks)
- **DTOs (Data Transfer Objects)**
- **Result Pattern**
- **Manejo global de errores**
- **Inyección de dependencias**
- **Swagger / OpenAPI**

---

## 📁 Estructura del proyecto

Mini API de Notas/
│── Controllers/
│ └── CategoriaController.cs
│── DALs/
│ └── CategoriaRepositoryCarpeta/
│── Dtos/
│ └── CategoriaDtosCarpeta/
│── Middlewares/
│ └── ManejadorErroresMiddleware.cs
│── Models/
│ ├── Categoria.cs
│ ├── Nota.cs
│ └── ApplicationDbContext.cs
│── Services/
│ └── CategoriaServiceCarpeta/
│── Migrations/
│── logs/
│── Program.cs
│── appsettings.json

---

## 🧱 Arquitectura

La API sigue una arquitectura por capas:

Controller → Service → Repository → DbContext → SQL Server

csharp
Copiar código

### ✔ Separación de responsabilidades
- **Controller**: recibe requests, valida y devuelve respuestas.
- **Service**: aplica lógica de negocio, normaliza datos, mapea a DTOs.
- **Repository**: acceso a EF Core.
- **DbContext**: mapea modelos a la base de datos.
- **Middleware**: captura excepciones globales y las registra en Serilog.

---

## 🗂 Modelos principales

### 🟦 Categoría

public class Categoria {
  public int Id { get; set; }
  public string Nombre { get; set; }
  public ICollection<Nota> Notas { get; set; }
}
🟩 Nota
csharp
Copiar código
public class Nota {
  public int Id { get; set; }
  public string Titulo { get; set; }
  public string Contenido { get; set; }
  public DateTime FechaCreacion { get; set; }
  public int CategoriaId { get; set; }
}
Relación: 1 Categoría → N Notas

🛠 Configuración principal (Program.cs)
Incluye:

Registro de Serilog

Configuración de EF Core + SQL Server

Inyección de dependencias para Servicios y Repositorios

Middleware global de errores

Swagger

📊 Logging con Serilog
El proyecto genera 3 tipos de logs:

logs/info-.log

logs/warning-.log

logs/error-.log

Cada categoría tiene su propio archivo y rotación diaria.

❗ Manejo global de errores
Todas las excepciones no manejadas son capturadas por:

nginx
Copiar código
ManejadorErroresMiddleware
Retornando:

json
Copiar código
{
  "status": 500,
  "mensaje": "Ha ocurrido un error inesperado. Intente más tarde."
}
📌 Endpoints de Categorías
Obtener todas las categorías
GET api/Categoria/obtener-categorias

Obtener categoría por ID
GET api/Categoria/obtener-categoria/{id}

Crear categoría
POST api/Categoria/crear-categoria
Body:

json
Copiar código
{
  "nombre": "trabajo"
}
Actualizar categoría
PUT api/Categoria/actualizar-categoria/{id}

Eliminar categoría
DELETE api/Categoria/eliminar-categoria/{id}

🧪 Pendiente por implementar
CRUD completo de Notas

Validaciones adicionales entre Categoría y Nota

Autenticación simple (JWT) — opcional en este proyecto

