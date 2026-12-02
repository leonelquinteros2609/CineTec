# CineTec — Sistema de Cartelera, Funciones y Reserva de Butacas (API REST)

API REST desarrollada en **.NET 10 / C#** para centralizar la gestión de cartelera cinematográfica, consulta de funciones programadas, disponibilidad de butacas por sala, autenticación mediante **JWT**, administración de películas y reserva transaccional de asientos evitando colisiones de concurrencia.

**Institución:** Universidad Católica Boliviana "San Pablo" — Cochabamba (Departamento de Ingeniería y Ciencias Exactas — Carrera de Ingeniería de Sistemas)  
**Docente:** Mg. Richard Canoa Cachi  
**Estudiantes:**
* Flor Celeste Senzano Guzmán
* Samuel Laubner Díaz
* Leonel Quinteros

---

## Tabla de Contenidos

1. [Descripción y Alcance Funcional](#1-descripción-y-alcance-funcional)
2. [Arquitectura de la Solución](#2-arquitectura-de-la-solución)
3. [Stack Tecnológico y Dependencias](#3-stack-tecnológico-y-dependencias)
4. [Actores y Roles del Sistema](#4-actores-y-roles-del-sistema)
5. [Casos de Uso Implementados (CU-01 a CU-09)](#5-casos-de-uso-implementados-cu-01-a-cu-09)
6. [Reglas de Negocio (RN-01 a RN-14)](#6-reglas-de-negocio-rn-01-a-rn-14)
7. [Modelo de Datos y Script SQL (`cinetec_db`)](#7-modelo-de-datos-y-script-sql-cinetec_db)
8. [Requisitos Previos, Instalación y Ejecución](#8-requisitos-previos-instalación-y-ejecución)
9. [Documentación Interactiva: Swagger UI y OpenAPI](#9-documentación-interactiva-swagger-ui-y-openapi)
10. [Pruebas con Postman y Usuarios de Prueba](#10-pruebas-con-postman-y-usuarios-de-prueba)
11. [Estructura del Repositorio y Convención Git](#11-estructura-del-repositorio-y-convención-git)

---

## 1. Descripción y Alcance Funcional

En un complejo de cine, mantener la información de cartelera, horarios y disponibilidad de butacas de forma dispersa dificulta la consulta y gestión de la programación. **CineTec** centraliza estas operaciones en una API REST modular.

| El sistema **SÍ** hace | El sistema **NO** hace |
| :--- | :--- |
| Registro e inicio de sesión de usuarios con hash **PBKDF2** y tokens **JWT** | Pago en línea de las entradas |
| Consulta de cartelera de películas activas | Venta de confitería (snacks y bebidas) |
| Consulta de funciones próximas con filtro opcional por fecha (`AAAA-MM-DD`) | Interfaz gráfica web/móvil (solo API REST) |
| Visualización del mapa de butacas de cada función (`libre` / `ocupada`) | Emisión o validación de entradas impresas o con código QR |
| Reserva transaccional de butacas con bloqueo pesimista (`FOR UPDATE`) | Programas de fidelización, promociones o descuentos |
| Consulta y cancelación de reservas propias con liberación de butacas | Integración con sistemas externos de boletería |
| Gestión completa de películas (`POST`, `PUT`, `DELETE` lógico) por Administrador | — |

---

## 2. Arquitectura de la Solución

La solución (`CineTec.slnx`) implementa una **arquitectura en 4 capas** combinando **Entity Framework Core** (para entidades principales y seguimiento de cambios), **Dapper** (para consultas complejas y reservas con bloqueo transaccional en MySQL) y el patrón **Unit of Work**.

```text
Cliente HTTP (Swagger UI / Postman)
        │  HTTP / JSON (+ Bearer JWT)
        ▼
┌─────────────────────────────────────────────────────────────────────────┐
│ CineTec.Api (carpeta CineTec/)                                          │
│  • Controllers: AuthController, MoviesController, ShowtimesController,  │
│                 ReservationsController                                  │
│  • Filters:     ExceptionHandlingMiddleware (BusinessException/ErrorResponse)│
│  • Responses:   ApiResponse<T>                                          │
│  • Program.cs:  JWT Bearer, DI, FluentValidation, OpenAPI/SwaggerUI     │
└───────────────────────────────┬─────────────────────────────────────────┘
                                │ depende de interfaces y servicios
                                ▼
┌───────────────────────────────────────┐   ┌─────────────────────────────┐
│ CineTec.Services                      │   │ CineTec.Core                │
│  • Services: UsuarioService,          │◄──┤  • Entities (BaseEntity,    │
│    PeliculaService, FuncionService,   │   │    Usuario, Pelicula, Sala, │
│    ReservaService                     │   │    Funcion, Butaca)         │
│  • Validators: UsuarioDtoValidator,   │   │  • DTOs, QueryFilters &     │
│    LoginDtoValidator,                 │   │    Exceptions (BusinessEx.) │
│    CrearPeliculaDtoValidator,         │   │  • Enums (RoleType)         │
│    CrearReservaDtoValidator           │   │  • Interfaces (IUnitOfWork, │
│  • Mappings:   MappingProfile         │   │    IDapperContext, Repos)   │
└───────────────────────────────┬───────┘   │  • Services: PasswordService│
                                │           └──────────────▲──────────────┘
                                ▼                          │
┌──────────────────────────────────────────────────────────┴──────────────┐
│ CineTec.Infrastructure (carpeta CineTec.Infrastucture/)                 │
│  • Data:         CineTecContext + Configurations/ (UserConfiguration,   │
│                  PeliculaConfiguration, SalaConfiguration, etc.),       │
│                  DapperContext (AsyncLocal)                             │
│  • Queries:      ReservaQueries                                         │
│  • Repositories: UnitOfWork, BaseRepository, UsuarioRepository,         │
│                  PeliculaRepository, FuncionRepository,                 │
│                  ReservaRepository (Dapper + FOR UPDATE),               │
│                  DbConnectionFactory                                    │
└───────────────────────────────┬─────────────────────────────────────────┘
                                │ SQL (MySqlConnector / Pomelo / Dapper)
                                ▼
                     ┌─────────────────────┐
                     │  MySQL (cinetec_db) │
                     └─────────────────────┘
```

### Seguridad Implementada
* **Hashing de contraseñas (`PasswordService`):** PBKDF2 con SHA-256, `SaltSize = 16`, `KeySize = 32` y `Iterations = 600000` (configurable en `PasswordOptions`). Incluye compatibilidad temporal para migrar contraseñas iniciales en texto plano a PBKDF2 tras el primer inicio de sesión exitoso.
* **Autenticación JWT (`JwtBearer`):** Tokens firmados con HMAC-SHA256 válidos por 2 horas con claims `NameIdentifier`, `Name`, `Email` y `Role`.
* **Autorización basada en Roles:** Atributos `[Authorize(Roles = ...)]` protegen las operaciones de cliente (`CU-06` a `CU-08`) y administrador (`CU-09`).

---

## 3. Stack Tecnológico y Dependencias

| Componente | Tecnología / Paquete | Versión |
| :--- | :--- | :--- |
| **Plataforma** | .NET / ASP.NET Core Web API | `10.0` (`net10.0`) |
| **ORM Principal** | `Microsoft.EntityFrameworkCore` / `.Design` / `.Tools` | `9.0.20` |
| **Proveedor MySQL EF Core** | `Pomelo.EntityFrameworkCore.MySql` | `9.0.0` |
| **Micro-ORM Transaccional** | `Dapper` | `2.1.72` |
| **Seguridad / Tokens** | `Microsoft.AspNetCore.Authentication.JwtBearer` | `10.0.15` |
| **Validación de Entrada** | `FluentValidation.AspNetCore` / `.DependencyInjectionExtensions` | `11.3.1` / `11.12.0` |
| **Mapeo Objeto-Objeto** | `AutoMapper` | `13.0.1` |
| **Documentación API** | `Microsoft.AspNetCore.OpenApi` + `Swashbuckle.AspNetCore` | `10.0.10` / `10.1.7` |
| **Base de Datos** | MySQL Server | `8.x` |

---

## 4. Actores y Roles del Sistema

Definidos en `CineTec.Core.Enums.RoleType`:

| Rol | Descripción | Casos de Uso Permitidos |
| :--- | :--- | :--- |
| **Visitante** *(sin token)* | Usuario no autenticado que consume endpoints públicos. | `CU-01`, `CU-02`, `CU-03`, `CU-04`, `CU-05` |
| **Cliente** | Espectador registrado (rol asignado por defecto si no se especifica otro). | Todo lo del Visitante + `CU-06`, `CU-07`, `CU-08` |
| **Taquillero** | Rol contemplado en el modelo de usuarios (`RoleType.Taquillero`). | Operaciones de consulta |
| **Administrador** | Responsable de la programación y cartelera del cine. | Todo lo del Visitante + `CU-09` |

---

## 5. Casos de Uso Implementados (CU-01 a CU-09)

Todos los endpoints envuelven las respuestas exitosas en el formato estándar `ApiResponse<T>` (`{ "data": ... }`).

| Código | Nombre | Actor | Método y Ruta | Acceso | Respuestas HTTP |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **CU-01** | Registrar Usuario | Visitante | `POST /api/auth/register` | Público | `200`, `400` |
| **CU-02** | Iniciar Sesión | Todos | `POST /api/auth/login` | Público | `200`, `401` |
| **CU-03** | Consultar Cartelera | Todos | `GET /api/movies` *(y `GET /api/movies/{id}`)* | Público | `200` *(y `404` por ID)* |
| **CU-04** | Consultar Funciones | Todos | `GET /api/showtimes?fecha=AAAA-MM-DD` | Público | `200` |
| **CU-05** | Ver Mapa de Butacas | Todos | `GET /api/showtimes/{id}/seats` | Público | `200`, `404` |
| **CU-06** | Reservar Butacas | Cliente | `POST /api/reservations` | JWT `Cliente` | `201`, `400`, `401`, `403`, `404`, `409` |
| **CU-07** | Consultar Mis Reservas | Cliente | `GET /api/reservations/me` | JWT `Cliente` | `200`, `401`, `403` |
| **CU-08** | Cancelar Reserva | Cliente | `DELETE /api/reservations/{id}` | JWT `Cliente` | `204`, `400`, `401`, `403`, `404` |
| **CU-09** | Gestionar Películas | Administrador | `POST /api/movies`<br>`PUT /api/movies/{id}`<br>`DELETE /api/movies/{id}` | JWT `Administrador` | `201` / `200` / `204`,<br>`400`, `401`, `403`, `404` |

*(El proyecto conserva adicionalmente `GET /weatherforecast` de la plantilla base de ASP.NET Core, oculto de Swagger para mantener la coherencia con los casos de uso).*

### Ejemplos de Cuerpos de Petición (JSON)

* **CU-01 (`POST /api/auth/register`):**
  ```json
  {
    "nombre": "Ana Torres",
    "correo": "ana@cinetec.com",
    "password": "Ana12345",
    "rol": null
  }
  ```
* **CU-02 (`POST /api/auth/login`):**
  ```json
  {
    "correo": "cliente@cinetec.com",
    "password": "Cliente123!"
  }
  ```
* **CU-06 (`POST /api/reservations` — requiere `Authorization: Bearer <token>`):**
  ```json
  {
    "funcionId": 1,
    "butacasIds": [1, 2]
  }
  ```
* **CU-09 (`POST /api/movies` y `PUT /api/movies/{id}` — requiere `Authorization: Bearer <token_admin>`):**
  ```json
  {
    "titulo": "Duna: Parte Dos",
    "sinopsis": "Paul Atreides se une a Chani y a los Fremen en una guerra de venganza.",
    "duracionMinutos": 166,
    "clasificacion": "PG-13",
    "genero": "Ciencia Ficción"
  }
  ```

---

## 6. Reglas de Negocio (RN-01 a RN-14)

| Código | Regla de Negocio | CU Relacionados |
| :--- | :--- | :--- |
| **RN-01** | El correo electrónico de cada usuario debe ser único en el sistema (error `400`: *"El correo electrónico ya se encuentra registrado"*). | CU-01 |
| **RN-02** | Si al registrarse no se indica un rol (o es inválido), el usuario se crea con el rol `Cliente`. | CU-01 |
| **RN-03** | Para iniciar sesión, el correo debe existir y la contraseña coincidir con el hash; si falla, responde `401` con *"Credenciales inválidas."* sin indicar cuál dato falló. | CU-02 |
| **RN-04** | Solo las películas con estado `Activa` forman parte de la cartelera visible pública. | CU-03, CU-09 |
| **RN-05** | Al listar sin filtro de fecha, solo se muestran funciones `Activa` cuya `fecha_hora_inicio` es igual o posterior a la hora actual. | CU-04 |
| **RN-06** | Si se envía una fecha válida (`AAAA-MM-DD`), se muestran las funciones de ese día; si el formato es inválido, el filtro se ignora sin arrojar error. | CU-04 |
| **RN-07** | El mapa de butacas solo puede consultarse para una función existente y con estado `Activa` (si no, `404 Not Found`). | CU-05 |
| **RN-08** | Las butacas válidas de una función corresponden únicamente a la sala donde se proyecta. | CU-05, CU-06 |
| **RN-09** | Una butaca no puede reservarse más de una vez para la misma función (bloqueo transaccional `FOR UPDATE` + respuesta `409 Conflict`). | CU-06 |
| **RN-10** | Solo se puede reservar en funciones activas que aún no han comenzado (`400 Bad Request` si ya inició o está inactiva). | CU-06 |
| **RN-11** | Un cliente solo puede consultar y cancelar sus propias reservas (`403 Forbidden` si intenta cancelar una reserva ajena). | CU-07, CU-08 |
| **RN-12** | Una reserva solo puede cancelarse antes de que comience la función (`400 Bad Request` si la función ya comenzó). | CU-08 |
| **RN-13** | Solo el rol `Administrador` puede crear, editar o dar de baja películas (`403 Forbidden` para otros roles). | CU-09 |
| **RN-14** | Una película no se elimina físicamente: se da de baja lógica cambiando su estado a `Inactiva`. | CU-09 |

---

## 7. Modelo de Datos y Script SQL (`cinetec_db`)

El esquema en MySQL (`cinetec_db`) cumple con la Tercera Forma Normal (3FN), manteniendo 3 atributos derivados justificados para evitar recálculos en cada consulta (`salas.capacidad`, `butacas.codigo` y `funciones.fecha_hora_fin`):

* **Tablas principales (mapeadas vía EF Core en `CineTecContext`):** `usuarios`, `peliculas`, `salas`, `butacas`, `funciones`.
* **Tablas transaccionales de reserva (gestionadas vía Dapper en `ReservaRepository`):** `compras`, `entradas`, `pagos`.

### Guía de Ejecución de la Base de Datos

El script completo con estructura DDL y datos semilla se encuentra en [`database/cinetec_db.sql`](database/cinetec_db.sql). Para inicializar la base de datos en un servidor MySQL local (puerto `3306`):

```powershell
mysql -u root -p < database/cinetec_db.sql
```
*(También puede abrir `database/cinetec_db.sql` directamente en MySQL Workbench y ejecutar todo el script).*

---

## 8. Requisitos Previos, Instalación y Ejecución

### Requisitos Previos
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* **MySQL Server 8.x** ejecutándose en `localhost:3306`
* Visual Studio 2022/2026, VS Code o terminal PowerShell / Bash

### Instalación y Configuración
1. **Clonar el repositorio:**
   ```powershell
   git clone https://github.com/leonelquinteros2609/CineTec.git
   cd CineTec
   ```
2. **Crear la base de datos:** Ejecute [`database/cinetec_db.sql`](database/cinetec_db.sql) en su instancia MySQL local.
3. **Configurar `CineTec/appsettings.json`:** Ajuste su contraseña de MySQL en `ConnectionStrings:ConnectionMySql` y verifique la configuración JWT (`SecretKey` de al menos 32 bytes):
   ```json
   {
     "ConnectionStrings": {
       "ConnectionMySql": "server=localhost;port=3306;database=cinetec_db;uid=root;pwd=root;"
     },
     "Authentication": {
       "SecretKey": "CineTec_Super_Secret_Key_For_JWT_Authentication_2026_UCB!",
       "Issuer": "CineTec.Api",
       "Audience": "CineTec.Client"
     },
     "PasswordOptions": {
       "SaltSize": 16,
       "KeySize": 32,
       "Iterations": 600000
     }
   }
   ```
4. **Restaurar dependencias, compilar y ejecutar:**
   ```powershell
   dotnet restore CineTec.slnx
   dotnet build CineTec.slnx
   dotnet run --project CineTec/CineTec.Api.csproj
   ```

### URLs Desplegadas y Locales
* **Producción (Azure App Service):** `https://cinetec-api-sl.azurewebsites.net`
* **Perfil local `http`:** `http://localhost:5227`
* **Perfil local `https`:** `https://localhost:7282` y `http://localhost:5227`
* **Perfil IIS Express (Visual Studio):** `https://localhost:44309`

---

## 9. Documentación Interactiva: Swagger UI y OpenAPI

Tanto en **Producción (Azure)** como en entorno local **Development**, la API expone el documento OpenAPI estándar y la interfaz interactiva de **Swagger UI** con soporte integrado para autenticación **JWT Bearer**:

| Recurso | URL Pública (Azure) | URL Local (Kestrel HTTP) |
| :--- | :--- | :--- |
| **Swagger UI (interactivo)** | `https://cinetec-api-sl.azurewebsites.net/swagger` | `http://localhost:5227/swagger` |
| **Swagger JSON** | `https://cinetec-api-sl.azurewebsites.net/swagger/v1/swagger.json` | `http://localhost:5227/swagger/v1/swagger.json` |
| **OpenAPI 3.x JSON** | `https://cinetec-api-sl.azurewebsites.net/openapi/v1.json` | `http://localhost:5227/openapi/v1.json` |

### Cómo probar endpoints protegidos en Swagger UI
1. Ejecute **`POST /api/auth/login`** desde Swagger con un usuario de prueba (`cliente@cinetec.com` o `admin@cinetec.com`).
2. Copie el valor del campo `data.token` de la respuesta JSON.
3. Haga clic en el botón **`Authorize`** (parte superior derecha de Swagger UI), pegue únicamente el token JWT en el cuadro **Value** y presione **Authorize**.
4. A partir de ese momento podrá invocar directamente **`CU-06` a `CU-09`** (`POST /api/reservations`, `GET /api/reservations/me`, `DELETE /api/reservations/{id}`, `POST/PUT/DELETE /api/movies`).

---

## 10. Pruebas con Postman y Usuarios de Prueba

El repositorio incluye los archivos de configuración y entorno en la carpeta [`Postman/`](Postman/).

### Usuarios Semilla
*(Si ejecutó [`database/cinetec_db.sql`](database/cinetec_db.sql) desde cero)*:
* **Administrador:** `admin@cinetec.com` / `Admin123!`
* **Taquillero:** `taquilla@cinetec.com` / `Taquilla123!`
* **Cliente:** `cliente@cinetec.com` / `Cliente123!`

*(Nota: en bases ya inicializadas previamente con datos de prueba del desarrollo, la contraseña inicial de estos usuarios puede ser `1234` antes de su migración automática a PBKDF2).*

---

## 11. Estructura del Repositorio y Convención Git

```text
CineTec/
├── CineTec/                      # Proyecto CineTec.Api (Controllers, Filters, Responses, Program.cs)
├── CineTec.Core/                 # Entidades, DTOs, QueryFilters, Exceptions, Interfaces, PasswordService
├── CineTec.Infrastucture/        # CineTecContext, Configurations/, DapperContext, UnitOfWork, Repositorios
├── CineTec.Services/             # Servicios de negocio, MappingProfile y Validadores FluentValidation
├── database/
│   └── cinetec_db.sql            # Script SQL de creación (8 tablas) y datos semilla
├── Postman/                      # Colecciones y globales de Postman
├── CineTec.slnx                  # Archivo de solución .NET
└── README.md                     # Documentación principal del proyecto
```

### Estructura de Ramas y Commits
* `main`: Código estable integrado y listo para evaluación.
* `develop` / ramas personales o `feature/*`: Desarrollo e integración por funcionalidad o caso de uso (p. ej. `feature/cu-06-reservar-butacas`).
* **Prefijos de commits:** `feat:`, `fix:`, `docs:`, `test:`.
