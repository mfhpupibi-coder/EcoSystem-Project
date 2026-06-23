# EcoSystem - Sistema de Gestión de Productos (Arquitectura N-Capas)

Este proyecto consiste en una **API REST** desarrollada en **.NET 8** estructurada bajo un patrón de **Arquitectura N-Capas**. El sistema permite realizar operaciones CRUD completas sobre una entidad de productos, persistiendo los datos de forma remota en una base de datos en la nube gestionada a través de **Supabase (PostgreSQL)**.

---

## 🛠️ Tecnologías Utilizadas

* **Backend:** .NET 8 (ASP.NET Core Web API)
* **ORM:** Entity Framework Core (EF Core) & Npgsql
* **Base de Datos Remota:** Supabase / PostgreSQL
* **Documentación de API:** Swagger / OpenAPI
* **Control de Versiones:** Git & GitHub

---

## 📐 Estructura del Proyecto (Arquitectura N-Capas)

La solución está dividida físicamente en proyectos independientes para asegurar la separación de responsabilidades:

1. **`EcoSystem.API` (Capa de Presentación / Servicios):** Contiene los controladores (`ProductosController.cs`), la configuración de la inyección de dependencias y los endpoints expuestos mediante Swagger.
2. **`EcoSystem.Business` (Capa de Lógica de Negocio):** Encargada de procesar las reglas de negocio y actuar como puente entre los servicios API y el acceso a datos.
3. **`EcoSystem.Data` (Capa de Acceso a Datos):** Contiene el contexto de la base de datos (`AppDbContext.cs`), las entidades del dominio (`Producto.cs`) y el historial de migraciones de Entity Framework.

---

## 🚀 Requisitos e Instalación

### 1. Clonar el repositorio
```bash
git clone <URL_DE_TU_REPOSITORIO_AQUÍ>
cd EcoSystem-Project