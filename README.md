<div align="center">

# BookRoot

> **Tu bitácora digital de lectura.** Una plataforma diseñada exclusivamente para apasionados de los libros.

[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![Supabase](https://img.shields.io/badge/Supabase-Database%20%26%20Auth-3ECF8E?style=for-the-badge&logo=supabase)](https://supabase.com/)
[![Open Library API](https://img.shields.io/badge/API-Open%20Library-028090?style=for-the-badge)](https://openlibrary.org/dev/docs/api/books)

</div>

 <br />

  [![BookRoot Preview](https://bookroot.net/images/og-image.png)](https://bookroot.net)

<br />


Link al proyecto: https://bookroot.net
  
---

## Tabla de Contenidos

- [Acerca del Proyecto](#acerca-del-proyecto)
- [Capturas de Pantalla](#capturas-de-pantalla)
- [Configuración de Secretos y Entorno](#configuración-de-secretos-y-entorno)
- [Ejecución del Proyecto](#ejecución-del-proyecto)
- [Características Principales](#características-principales)
- [Próximas Funcionalidades](#próximas-funcionalidades-roadmap)

---

## Acerca del Proyecto

**BookRoot** es una plataforma web interactiva inspirada en redes sociales como Letterboxd, pero centrada íntegramente en la literatura. Permite a los usuarios llevar un registro minucioso de sus lecturas, calificar obras, organizar listas temáticas, hacer seguimiento de libros pendientes, desbloquear logros de lectura y explorar la actividad literaria de sus amigos.

Toda la información bibliográfica es alimentada mediante la integración con la **API de Open Library**.

---

## Capturas de Pantalla

| **Landing Page** | **Home / Actividad** |
| :---: | :---: |
| ![Landing Page](https://github.com/user-attachments/assets/883d1372-330e-4fa6-bb83-0c18960aa1e2) | ![Home](https://github.com/user-attachments/assets/de13c412-e8d5-4ae3-a115-5e5a89338ebe) |

| **Búsqueda de Libros** | **Libros Completados y Pendientes** |
| :---: | :---: |
| ![Search](https://github.com/user-attachments/assets/64b2f2b7-753a-4fb9-97fa-02cdf26ed7d2) | ![Reading & Completed](https://github.com/user-attachments/assets/312a904c-dd7e-4c0b-81c6-d4a7aa05cec2) |

| **Listas de Libros** | **Perfil de Usuario** |
| :---: | :---: |
| ![Lists](https://github.com/user-attachments/assets/9271bc6b-3905-4f95-8f54-ed9ec85c1609) | ![Profile](https://github.com/user-attachments/assets/19876610-9cf8-4ac7-a846-47eb9cc7dffe) |

---

## Configuración de Secretos y Entorno

Para ejecutar la aplicación es necesario configurar las llaves de acceso a **Supabase** y la configuración de **JWT**.


```json
{
  "SUPABASE_URL": "https://tu-proyecto.supabase.co",
  "SUPABASE_KEY": "tu-anon-key-de-supabase",
  "SUPABASE_SERVICE_KEY": "tu-service-role-key-de-supabase",
  "Authentication": {
    "JwtSecret": "tu-jwt-secret-personalizado",
    "SupabaseJwtSecret": "tu-supabase-jwt-secret",
    "ValidIssuer": "https://tu-proyecto.supabase.co/auth/v1",
    "ValidAudience": "authenticated"
  }
}

```

---

## Ejecución del Proyecto

### Opción 1: Ejecución con .NET CLI

#### Requisitos Previos

* [.NET 8.0 SDK](https://www.google.com/search?q=https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

#### Pasos:

1. **Clonar el repositorio**:
```bash
git clone https://github.com/MontserratNunez/BookRoot.git
```


2. **Restaurar dependencias**:
```bash
dotnet restore BookDiary/BookDiary.csproj
```


3. **Compilar el proyecto**:
```bash
dotnet build
```


4. **Ejecutar la aplicación**:
```bash
dotnet run --project BookDiary/BookDiary.csproj
```


5. Accede desde tu navegador en la URL especificada en la consola.

---

### Opción 2: Ejecución con Docker

El proyecto cuenta con un `Dockerfile`.

#### Pasos para ejecutar con Docker:

1. **Construir la imagen**:
Ejecuta el siguiente comando en la raíz del repositorio donde se encuentra el `Dockerfile`:
```bash
docker build -t bookroot .

```


2. **Ejecutar el contenedor pasando las variables de entorno**:
```bash
docker run -d \
  -p 8080:8080 \
  -e SUPABASE_URL="https://tu-proyecto.supabase.co" \
  -e SUPABASE_KEY="tu-anon-key" \
  -e SUPABASE_SERVICE_KEY="tu-service-role-key" \
  -e Authentication__JwtSecret="tu-jwt-secret" \
  -e Authentication__SupabaseJwtSecret="tu-supabase-jwt-secret" \
  -e Authentication__ValidIssuer="https://tu-proyecto.supabase.co/auth/v1" \
  -e Authentication__ValidAudience="authenticated" \
  --name bookroot-app \
  bookroot

```


3. **Acceder a la aplicación**:
Abre tu navegador e ingresa a `http://localhost:8080`.

---

## Características Principales

### Autenticación y Perfiles
- **Autenticación Segura**: Registro e inicio de sesión mediante Supabase Auth.
- **Perfil Personalizable**: Edición de avatar, biografía, nombre de usuario y **Top 4 de Libros Favoritos**.
- **Visualización Social**: Posibilidad de explorar perfiles de otros usuarios, ver sus lecturas actuales, libros leídos y listas públicas.
- **Eliminación de Cuenta**: Modal con confirmación para la eliminación permanente del perfil y desactivación del usuario.

### Exploración y Búsqueda
- **Integración Open Library**: Búsqueda global de libros por título, autor o clave.
- **Detalle del Libro**: Ficha con metadatos completos, opción para calificar (1 a 5 estrellas) y botones para añadir a *Leyendo* o *Diario*.

### Diario de Lectura (Journal)
- **Historial Cronológico**: Agrupación automática de libros leídos por **Año** y **Mes**.
- **Gestión de Lecturas**: Opción de guardar libros con o sin fecha especificada.
- **Gestión de Estado**: Posibilidad de editar fechas, modificar calificaciones o remover libros del historial.

### Leyendo y Pendientes
- Registro de lecturas actuales en curso.
- Transición rápida a "Completado" (con asignación de calificación y fecha predeterminada en el día actual).

### Listas Personalizadas
- Creación de listas temáticas (ej. *Libros de Romance*, *Novelas de Caballería*, *Sci-Fi Clásico*).
- **Límites de uso**:
  - Máximo **10 listas** por usuario.
  - Máximo **50 libros** por lista.
- Acceso directo desde el perfil del usuario mediante el botón dedicado debajo de la sección de logros.

### Sistema de Logros
- Desbloqueo de insignias por hitos de lectura alcanzados.
- Muestrario visual de logros integrados en la vista principal del perfil del usuario.

### Exportación Visual
- **Exportación a HTML**: Genera una vista web descargable y estéticamente atractiva de tus libros leídos.
- **Filtros de Exportación**: Todos los libros, último año, rango personalizado de años o último mes.

---

## Próximas Funcionalidades

* [ ] Agregar cantidad de páginas completadas en pendientes.
* [ ] Agregar lista de deseos.

---
