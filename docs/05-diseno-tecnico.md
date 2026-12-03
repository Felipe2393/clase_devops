# Diseño Técnico – Plataforma ITSM & Asset Management DevOps

## 1. Introducción

El presente documento describe la arquitectura técnica y la organización de los componentes de software de la Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

Se establecen las tecnologías, estructura de la solución, responsabilidades de sus componentes, diseño de API, integración con la base de datos y mecanismos de comunicación.

La arquitectura propuesta busca facilitar el mantenimiento, la escalabilidad, la seguridad y la automatización del ciclo de vida de la aplicación.

## 2. Objetivos del diseño técnico

- Definir la arquitectura general de la solución.
- Establecer las tecnologías que se utilizarán.
- Organizar el backend y frontend.
- Definir la estructura de la API REST.
- Establecer la integración con PostgreSQL.
- Determinar los mecanismos de configuración y seguridad.
- Preparar la aplicación para su ejecución mediante contenedores.
- Facilitar la integración con los procesos DevOps y la infraestructura en Azure.

## 3. Stack tecnológico

| Componente | Tecnología | Propósito |
|---|---|---|
| Lenguaje backend | C# | Desarrollo de la lógica de negocio. |
| Framework backend | ASP.NET Core Web API | Exposición de servicios REST. |
| Plataforma | .NET 10 LTS | Ejecución de la aplicación. |
| ORM | Entity Framework Core | Acceso y persistencia de datos. |
| Base de datos | PostgreSQL | Almacenamiento relacional. |
| Proveedor EF Core | Npgsql | Integración con PostgreSQL. |
| Frontend | HTML5, CSS3 y JavaScript | Interfaz web. |
| Framework CSS | Bootstrap | Diseño adaptable. |
| Contenedores | Docker | Empaquetado de la aplicación. |
| Orquestación local | Docker Compose | Ejecución coordinada de servicios. |
| Control de versiones | Git y GitHub | Administración del código fuente. |
| CI/CD | GitHub Actions | Automatización de integración y despliegue. |
| Infraestructura | Terraform | Aprovisionamiento como código. |
| Nube | Microsoft Azure | Plataforma de infraestructura. |
| Orquestación de contenedores | Kubernetes / AKS | Administración de contenedores. |
| Monitoreo | Prometheus y Grafana | Observabilidad técnica. |

## 4. Arquitectura general

La solución utilizará una arquitectura modular monolítica.

Este enfoque permitirá desarrollar una aplicación centralizada, organizada internamente por módulos y responsabilidades, evitando la complejidad operativa de una arquitectura de microservicios.

Los componentes principales serán:

1. Frontend web.
2. Backend ASP.NET Core Web API.
3. Capa de aplicación.
4. Capa de dominio.
5. Capa de infraestructura.
6. Base de datos PostgreSQL.

### 4.1. Descripción de componentes

**Frontend web**

Proporcionará las interfaces de interacción para administradores, técnicos y usuarios solicitantes.

Será desarrollado con HTML, CSS, Bootstrap y JavaScript.

**Backend API**

Gestionará las solicitudes provenientes del frontend y expondrá los endpoints REST necesarios para las operaciones del sistema.

**Capa de aplicación**

Contendrá los servicios de aplicación, coordinación de operaciones y ejecución de casos de uso.

**Capa de dominio**

Contendrá las entidades, reglas de negocio y lógica central de la plataforma.

**Capa de infraestructura**

Gestionará el acceso a PostgreSQL, Entity Framework Core y otros servicios técnicos.

**Base de datos**

Almacenará usuarios, incidencias, activos, mantenimientos e historial de operaciones.

### 4.2. Diagrama de arquitectura lógica

```mermaid
flowchart TD
    U[Usuarios de la plataforma] --> F[Frontend web]
    F --> API[ASP.NET Core Web API]
    API --> APP[Capa de aplicación]
    APP --> DOM[Capa de dominio]
    APP --> INF[Capa de infraestructura]
    INF --> ORM[Entity Framework Core]
    ORM --> DB[(PostgreSQL)]
```

## 5. Organización de la solución backend

El backend estará organizado en proyectos separados dentro de una solución .NET.

La separación permitirá mantener responsabilidades claras y facilitar las pruebas y el mantenimiento.

### 5.1. Proyectos principales

| Proyecto | Responsabilidad |
|---|---|
| ITSM.Api | Controladores, endpoints, configuración y ejecución de la API. |
| ITSM.Application | Servicios de aplicación y casos de uso. |
| ITSM.Domain | Entidades y reglas de negocio. |
| ITSM.Infrastructure | Persistencia, Entity Framework Core y acceso a datos. |
| ITSM.Tests | Pruebas automatizadas de la solución. |

### 5.2. Dependencias entre proyectos

Las dependencias seguirán el principio de separación de responsabilidades:

- ITSM.Domain no dependerá de los demás proyectos.
- ITSM.Application dependerá de ITSM.Domain.
- ITSM.Infrastructure implementará las necesidades de persistencia definidas por las capas internas.
- ITSM.Api integrará los componentes necesarios para ejecutar la aplicación.
- ITSM.Tests verificará el comportamiento de los componentes.

### 5.3. Estructura inicial de carpetas

```text
src/
├── ITSM.Api/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Extensions/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── ITSM.Application/
│   ├── Interfaces/
│   ├── DTOs/
│   ├── Services/
│   └── UseCases/
│
├── ITSM.Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   └── Exceptions/
│
└── ITSM.Infrastructure/
    ├── Persistence/
    ├── Repositories/
    ├── Configurations/
    └── Migrations/

tests/
└── ITSM.Tests/
```

Esta estructura representa la organización inicial prevista y podrá ampliarse conforme se incorporen los módulos funcionales.

## 6. Diseño del backend

El backend será responsable de procesar las solicitudes, validar las reglas de negocio y administrar la persistencia.

### 6.1. Responsabilidades

- Gestionar autenticación y autorización.
- Administrar usuarios y roles.
- Registrar y gestionar incidencias.
- Administrar activos tecnológicos.
- Registrar mantenimientos.
- Consultar reportes e indicadores.
- Validar datos de entrada.
- Gestionar errores y excepciones.
- Registrar información relevante para auditoría y diagnóstico.

### 6.2. Controladores

Los controladores expondrán los endpoints de cada módulo.

Controladores previstos:

- AuthController.
- UsuariosController.
- IncidenciasController.
- CategoriasController.
- ActivosController.
- MantenimientosController.
- ReportesController.

### 6.3. Servicios de aplicación

Los servicios concentrarán la coordinación de las operaciones funcionales.

Servicios previstos:

- AuthService.
- UsuarioService.
- IncidenciaService.
- ActivoService.
- MantenimientoService.
- ReporteService.

La lógica de negocio no deberá concentrarse directamente en los controladores.

## 7. Diseño de API REST

La comunicación entre frontend y backend se realizará mediante HTTP utilizando endpoints REST y formato JSON.

La API utilizará el prefijo:

`/api/v1`

### 7.1. Endpoints previstos

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /api/v1/auth/login | Iniciar sesión. |
| GET | /api/v1/usuarios | Listar usuarios. |
| GET | /api/v1/usuarios/{id} | Consultar usuario. |
| POST | /api/v1/usuarios | Registrar usuario. |
| PUT | /api/v1/usuarios/{id} | Actualizar usuario. |
| GET | /api/v1/incidencias | Listar incidencias. |
| GET | /api/v1/incidencias/{id} | Consultar incidencia. |
| POST | /api/v1/incidencias | Registrar incidencia. |
| PUT | /api/v1/incidencias/{id} | Actualizar incidencia. |
| PATCH | /api/v1/incidencias/{id}/asignacion | Asignar técnico. |
| PATCH | /api/v1/incidencias/{id}/estado | Cambiar estado. |
| GET | /api/v1/incidencias/{id}/historial | Consultar historial. |
| GET | /api/v1/activos | Listar activos. |
| GET | /api/v1/activos/{id} | Consultar activo. |
| POST | /api/v1/activos | Registrar activo. |
| PUT | /api/v1/activos/{id} | Actualizar activo. |
| GET | /api/v1/mantenimientos | Listar mantenimientos. |
| POST | /api/v1/mantenimientos | Registrar mantenimiento. |
| PUT | /api/v1/mantenimientos/{id} | Actualizar mantenimiento. |
| GET | /api/v1/reportes/incidencias | Consultar indicadores de incidencias. |
| GET | /api/v1/reportes/activos | Consultar indicadores de activos. |

Los endpoints representan el diseño inicial de la API. Su implementación y validación se realizarán durante el desarrollo.

### 7.2. Códigos de respuesta HTTP

La API utilizará códigos HTTP adecuados para comunicar el resultado de las operaciones.

- 200 OK: operación ejecutada correctamente.
- 201 Created: recurso creado.
- 204 No Content: operación completada sin contenido de respuesta.
- 400 Bad Request: solicitud inválida.
- 401 Unauthorized: usuario no autenticado.
- 403 Forbidden: usuario sin permisos suficientes.
- 404 Not Found: recurso no encontrado.
- 409 Conflict: conflicto con el estado o integridad del recurso.
- 500 Internal Server Error: error interno del servidor.

## 8. Diseño del frontend

El frontend será una aplicación web ligera desarrollada con tecnologías web estándar.

### 8.1. Tecnologías

- HTML5.
- CSS3.
- Bootstrap 5.
- JavaScript.
- Fetch API para comunicación con el backend.

### 8.2. Interfaces principales

- Inicio de sesión.
- Panel principal.
- Gestión de usuarios.
- Mesa de ayuda.
- Registro y consulta de incidencias.
- Gestión de activos.
- Gestión de mantenimientos.
- Reportes e indicadores.

### 8.3. Características de interfaz

- Diseño adaptable a diferentes resoluciones.
- Navegación organizada por módulos.
- Formularios con validaciones.
- Tablas para consulta de información.
- Mensajes de confirmación y error.
- Acceso a funcionalidades según el perfil del usuario.

## 9. Integración con PostgreSQL

La persistencia se realizará mediante Entity Framework Core.

Se utilizará el proveedor Npgsql para la comunicación con PostgreSQL.

### 9.1. Responsabilidades de persistencia

- Configuración del contexto de base de datos.
- Mapeo de entidades.
- Definición de relaciones.
- Configuración de restricciones.
- Ejecución de consultas.
- Administración de migraciones.
- Control de transacciones cuando corresponda.

### 9.2. Gestión de migraciones

Las migraciones permitirán mantener el esquema de la base de datos alineado con la evolución de las entidades C#.

Los cambios serán versionados junto con el código fuente y se aplicarán de forma controlada en cada ambiente.

## 10. Configuración y variables de entorno

La aplicación utilizará configuración externa para separar los parámetros del código fuente.

Variables previstas:

| Variable | Propósito |
|---|---|
| ASPNETCORE_ENVIRONMENT | Identificar el ambiente de ejecución. |
| ConnectionStrings__DefaultConnection | Configurar la conexión a PostgreSQL. |
| JWT_SECRET | Secreto para la firma de tokens, si se implementa JWT. |
| JWT_ISSUER | Emisor de los tokens. |
| JWT_AUDIENCE | Audiencia de los tokens. |

Los valores sensibles no se almacenarán en archivos versionados ni en el código fuente.

Los secretos se administrarán mediante mecanismos adecuados para cada ambiente.

## 11. Seguridad de la aplicación

Se considerarán los siguientes controles:

- Autenticación de usuarios.
- Autorización basada en roles.
- Hashing seguro de contraseñas.
- Validación de entradas.
- Protección de endpoints.
- Uso de HTTPS en ambientes desplegados.
- Gestión segura de secretos.
- Manejo controlado de errores.
- Registro de eventos relevantes.
- Dependencias actualizadas.
- Análisis de vulnerabilidades en imágenes y configuración de infraestructura.

La implementación de los mecanismos específicos se validará durante las etapas de desarrollo y pruebas.

## 12. Contenerización

La aplicación será empaquetada mediante Docker.

Se utilizarán imágenes basadas en .NET 10 para compilar y ejecutar el backend.

Se prevé una estrategia de construcción multi-stage para reducir el tamaño de la imagen final y separar las dependencias de compilación de las de ejecución.

Docker Compose permitirá ejecutar localmente los componentes necesarios:

- Backend API.
- Base de datos PostgreSQL.
- Frontend web, según la estrategia de publicación seleccionada.

La configuración de cada servicio se administrará mediante variables de entorno y volúmenes cuando corresponda.

## 13. Ejecución y despliegue

La aplicación se preparará para ejecutarse inicialmente en un entorno local mediante Docker Compose.

Posteriormente se integrará con la infraestructura definida mediante Terraform en Microsoft Azure.

La arquitectura de despliegue prevista considera:

- Azure Container Registry para almacenar imágenes.
- Azure Kubernetes Service para ejecutar contenedores.
- PostgreSQL como servicio de persistencia.
- GitHub Actions para automatizar los procesos CI/CD.
- Prometheus y Grafana para monitoreo técnico.

La modalidad definitiva de alojamiento de PostgreSQL y la configuración de red se detallarán en el diseño de infraestructura.

## 14. Observabilidad y monitoreo técnico

La solución contemplará mecanismos de observabilidad para supervisar la salud técnica de la aplicación y su infraestructura.

Se utilizarán:

**Prometheus**

- Recolección de métricas.
- Consulta de métricas.
- Supervisión de recursos y servicios.

**Grafana**

- Visualización de métricas.
- Paneles de monitoreo.
- Seguimiento del estado de los contenedores y pods.
- Indicadores de CPU y memoria.
- Supervisión de disponibilidad.

Los indicadores técnicos se diferenciarán de los indicadores funcionales del módulo de reportes de la aplicación.

## 15. Control de versiones y organización del repositorio

El código fuente se administrará mediante Git y GitHub.

La estructura general prevista será:

```text
devops-proyecto/
├── docs/
├── src/
├── tests/
├── infra/
├── docker/
├── k8s/
├── .github/
│   └── workflows/
├── docker-compose.yml
├── .gitignore
└── README.md
```

El repositorio permitirá organizar el código, la documentación, la infraestructura como código y los pipelines de automatización.

## 16. Consideraciones de calidad

La implementación deberá considerar:

- Separación de responsabilidades.
- Código mantenible y organizado.
- Validación de datos.
- Manejo centralizado de errores.
- Pruebas unitarias.
- Pruebas de integración.
- Documentación de endpoints.
- Análisis de seguridad.
- Control de versiones.
- Automatización de compilación y pruebas.

## 17. Consideraciones finales

El diseño técnico establece una arquitectura modular monolítica basada en ASP.NET Core Web API, C# y PostgreSQL.

La solución será preparada para ejecutarse en contenedores y posteriormente integrarse con una infraestructura en Microsoft Azure.

Este documento servirá como referencia técnica para las etapas de desarrollo, contenerización, automatización CI/CD, infraestructura como código y monitoreo.

Las decisiones de implementación podrán ajustarse durante el desarrollo cuando existan justificaciones técnicas, manteniendo los objetivos y el alcance funcional definidos para el proyecto.