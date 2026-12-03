# Diseño de Base de Datos – Plataforma ITSM & Asset Management DevOps

## 1. Introducción

El presente documento establece el diseño lógico de la base de datos de la Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

La base de datos permitirá almacenar y relacionar la información correspondiente a usuarios, roles, incidencias, solicitudes de soporte, activos tecnológicos, mantenimientos e historial de actividades.

Se utilizará PostgreSQL como sistema gestor de base de datos y Entity Framework Core como herramienta de persistencia y mapeo objeto-relacional.

## 2. Objetivos

- Definir las entidades principales de la plataforma.
- Establecer los atributos y tipos de datos de cada entidad.
- Identificar las relaciones entre las entidades.
- Definir claves primarias y foráneas.
- Establecer restricciones de integridad.
- Facilitar la implementación mediante Entity Framework Core.
- Garantizar la trazabilidad de incidencias, activos y mantenimientos.

## 3. Sistema gestor de base de datos

**Motor:** PostgreSQL.

**Tecnología de acceso:** Entity Framework Core.

**Proveedor de datos:** Npgsql.EntityFrameworkCore.PostgreSQL.

**Estrategia de implementación:** Code First, utilizando entidades C# y migraciones para crear y actualizar el esquema de la base de datos.

La configuración de conexión se realizará mediante variables de entorno y mecanismos seguros de administración de secretos. Las credenciales no se almacenarán directamente en el repositorio.

## 4. Modelo de datos

El modelo estará compuesto por las siguientes entidades:

| Entidad | Descripción |
|---|---|
| Roles | Perfiles y permisos generales de acceso. |
| Usuarios | Personas que utilizan la plataforma. |
| Categorias | Clasificación de incidencias y solicitudes. |
| Incidencias | Solicitudes e incidencias registradas. |
| HistorialIncidencias | Registro de cambios y actividades de atención. |
| Activos | Inventario de equipos y recursos tecnológicos. |
| Mantenimientos | Actividades de mantenimiento asociadas a activos. |

## 5. Definición de entidades

### 5.1. Entidad Roles

Almacena los perfiles de acceso disponibles en la plataforma.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| Nombre | varchar(50) | NOT NULL, UNIQUE |
| Descripcion | varchar(250) | NULL |

Roles iniciales:

- Administrador.
- Técnico.
- Solicitante.

### 5.2. Entidad Usuarios

Almacena los datos de los usuarios registrados.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| Nombre | varchar(100) | NOT NULL |
| Apellido | varchar(100) | NOT NULL |
| Correo | varchar(150) | NOT NULL, UNIQUE |
| PasswordHash | varchar(500) | NOT NULL |
| Activo | boolean | NOT NULL |
| FechaCreacion | timestamp with time zone | NOT NULL |
| RolId | integer | FK, NOT NULL |

Relación:

- Un rol puede estar asociado a múltiples usuarios.
- Cada usuario tendrá un rol principal.

### 5.3. Entidad Categorias

Almacena las categorías utilizadas para clasificar incidencias y solicitudes.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| Nombre | varchar(100) | NOT NULL, UNIQUE |
| Descripcion | varchar(250) | NULL |
| Activo | boolean | NOT NULL |

Categorías iniciales:

- Hardware.
- Software.
- Redes.
- Sistemas.
- Correo electrónico.
- Impresoras.
- Accesos y permisos.
- Otros.

### 5.4. Entidad Incidencias

Almacena las incidencias y solicitudes registradas en la plataforma.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| Codigo | varchar(30) | NOT NULL, UNIQUE |
| Titulo | varchar(150) | NOT NULL |
| Descripcion | text | NOT NULL |
| Tipo | varchar(30) | NOT NULL |
| Prioridad | varchar(20) | NOT NULL |
| Estado | varchar(30) | NOT NULL |
| FechaCreacion | timestamp with time zone | NOT NULL |
| FechaAsignacion | timestamp with time zone | NULL |
| FechaAtencion | timestamp with time zone | NULL |
| FechaResolucion | timestamp with time zone | NULL |
| FechaCierre | timestamp with time zone | NULL |
| Solucion | text | NULL |
| SolicitanteId | integer | FK, NOT NULL |
| TecnicoId | integer | FK, NULL |
| CategoriaId | integer | FK, NOT NULL |
| ActivoId | integer | FK, NULL |

Valores iniciales:

**Tipo:**
- Incidencia.
- Solicitud.

**Prioridad:**
- Baja.
- Media.
- Alta.
- Crítica.

**Estado:**
- Abierto.
- Asignado.
- En proceso.
- Resuelto.
- Cerrado.

Relaciones:

- Cada incidencia pertenece a un usuario solicitante.
- Una incidencia puede tener un técnico asignado.
- Cada incidencia pertenece a una categoría.
- Una incidencia puede estar relacionada con un activo tecnológico.
- Una incidencia puede tener múltiples registros de historial.

### 5.5. Entidad HistorialIncidencias

Almacena los cambios y actividades realizados durante la atención de una incidencia.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| IncidenciaId | integer | FK, NOT NULL |
| UsuarioId | integer | FK, NOT NULL |
| EstadoAnterior | varchar(30) | NULL |
| EstadoNuevo | varchar(30) | NULL |
| Comentario | text | NULL |
| FechaRegistro | timestamp with time zone | NOT NULL |

La entidad permitirá registrar:

- Creación de incidencias.
- Cambios de estado.
- Asignaciones de técnicos.
- Comentarios.
- Actividades de diagnóstico.
- Soluciones registradas.
- Cierre de solicitudes.

Los registros históricos deberán conservarse para mantener la trazabilidad de la atención.

### 5.6. Entidad Activos

Almacena la información del inventario tecnológico.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| CodigoInventario | varchar(50) | NOT NULL, UNIQUE |
| Tipo | varchar(50) | NOT NULL |
| Nombre | varchar(150) | NOT NULL |
| Marca | varchar(100) | NULL |
| Modelo | varchar(100) | NULL |
| NumeroSerie | varchar(100) | NULL, UNIQUE cuando esté informado |
| Caracteristicas | text | NULL |
| Estado | varchar(30) | NOT NULL |
| Ubicacion | varchar(150) | NULL |
| FechaAdquisicion | date | NULL |
| UsuarioResponsableId | integer | FK, NULL |
| FechaRegistro | timestamp with time zone | NOT NULL |

Tipos de activos iniciales:

- Computadora.
- Laptop.
- Impresora.
- Servidor.
- Equipo de red.
- Otro.

Estados:

- Disponible.
- Asignado.
- En mantenimiento.
- De baja.

Relaciones:

- Un usuario puede tener múltiples activos asignados.
- Un activo puede estar relacionado con múltiples incidencias.
- Un activo puede tener múltiples mantenimientos.

### 5.7. Entidad Mantenimientos

Almacena las actividades de mantenimiento preventivo y correctivo.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| ActivoId | integer | FK, NOT NULL |
| Tipo | varchar(30) | NOT NULL |
| Estado | varchar(30) | NOT NULL |
| Descripcion | text | NOT NULL |
| FechaProgramada | timestamp with time zone | NULL |
| FechaEjecucion | timestamp with time zone | NULL |
| Observaciones | text | NULL |
| ResponsableId | integer | FK, NULL |
| FechaRegistro | timestamp with time zone | NOT NULL |

Tipos:

- Preventivo.
- Correctivo.

Estados:

- Pendiente.
- En proceso.
- Completado.
- Cancelado.

Relaciones:

- Cada mantenimiento pertenece a un activo.
- Un usuario responsable puede registrar o ejecutar múltiples mantenimientos.

### 5.8. Entidad HistorialActivos

Almacena el historial de cambios realizados sobre los activos tecnológicos.

| Campo | Tipo de dato | Restricciones |
|---|---|---|
| Id | integer | PK, autoincremental |
| ActivoId | integer | FK, NOT NULL |
| UsuarioId | integer | FK, NOT NULL |
| CampoModificado | varchar(50) | NOT NULL |
| ValorAnterior | text | NULL |
| ValorNuevo | text | NULL |
| Comentario | text | NULL |
| FechaRegistro | timestamp with time zone | NOT NULL |

La entidad permitirá registrar:

- Cambios de estado de los activos.
- Cambios de usuario responsable.
- Modificaciones relevantes de información del activo.
- Usuario que realizó cada modificación.
- Fecha y detalle de cada cambio.

Los registros históricos se conservarán para garantizar la trazabilidad de los activos tecnológicos.

## 6. Relaciones entre entidades

Las relaciones principales entre las entidades serán:

- **Roles – Usuarios:** relación uno a muchos (1:N). Un rol puede estar asociado a múltiples usuarios y cada usuario pertenece a un único rol.
- **Usuarios – Incidencias (solicitante):** relación uno a muchos (1:N). Un usuario puede registrar múltiples incidencias y cada incidencia tiene un único usuario solicitante.
- **Usuarios – Incidencias (técnico asignado):** relación uno a muchos (1:N) con asignación opcional. Un usuario puede tener cero o múltiples incidencias asignadas y cada incidencia puede tener cero o un técnico asignado.
- **Categorías – Incidencias:** relación uno a muchos (1:N). Una categoría puede clasificar múltiples incidencias y cada incidencia pertenece a una única categoría.
- **Incidencias – HistorialIncidencias:** relación uno a muchos (1:N). Una incidencia puede tener múltiples registros históricos y cada registro pertenece a una única incidencia.
- **Usuarios – HistorialIncidencias:** relación uno a muchos (1:N). Un usuario puede generar múltiples registros históricos y cada registro identifica al usuario que realizó la actividad.
- **Activos – Incidencias:** relación uno a muchos (1:N) con asociación opcional. Un activo puede estar relacionado con cero o múltiples incidencias y cada incidencia puede estar asociada con cero o un activo.
- **Usuarios – Activos (responsable):** relación uno a muchos (1:N) con asignación opcional. Un usuario puede ser responsable de cero o múltiples activos y cada activo puede tener cero o un usuario responsable.
- **Activos – Mantenimientos:** relación uno a muchos (1:N). Un activo puede tener múltiples registros de mantenimiento y cada mantenimiento corresponde a un único activo.
- **Usuarios – Mantenimientos (responsable):** relación uno a muchos (1:N) con asignación opcional. Un usuario puede ser responsable de cero o múltiples mantenimientos y cada mantenimiento puede tener cero o un usuario responsable.
- **Activos – HistorialActivos:** relación uno a muchos (1:N). Un activo puede tener múltiples registros históricos y cada registro pertenece a un único activo.
- **Usuarios – HistorialActivos:** relación uno a muchos (1:N). Un usuario puede generar múltiples registros históricos y cada registro identifica al usuario que realizó el cambio.

## 7. Diagrama entidad-relación

```mermaid
erDiagram
    ROLES ||--o{ USUARIOS : asigna
    USUARIOS ||--o{ INCIDENCIAS : solicita
    USUARIOS o|--o{ INCIDENCIAS : atiende
    CATEGORIAS ||--o{ INCIDENCIAS : clasifica
    INCIDENCIAS ||--o{ HISTORIAL_INCIDENCIAS : registra
    USUARIOS ||--o{ HISTORIAL_INCIDENCIAS : realiza
    ACTIVOS o|--o{ INCIDENCIAS : relacionado
    USUARIOS o|--o{ ACTIVOS : responsable
    ACTIVOS ||--o{ MANTENIMIENTOS : tiene
    USUARIOS o|--o{ MANTENIMIENTOS : ejecuta
    ACTIVOS ||--o{ HISTORIAL_ACTIVOS : registra
    USUARIOS ||--o{ HISTORIAL_ACTIVOS : modifica

    ROLES {
        int Id PK
        string Nombre
        string Descripcion
    }

    USUARIOS {
        int Id PK
        string Nombre
        string Apellido
        string Correo
        string PasswordHash
        int RolId FK
    }

    CATEGORIAS {
        int Id PK
        string Nombre
        string Descripcion
    }

    INCIDENCIAS {
        int Id PK
        string Codigo
        string Titulo
        string Estado
        string Prioridad
        int SolicitanteId FK
        int TecnicoId FK
        int CategoriaId FK
        int ActivoId FK
    }

    HISTORIAL_INCIDENCIAS {
        int Id PK
        int IncidenciaId FK
        int UsuarioId FK
        string EstadoAnterior
        string EstadoNuevo
        datetime FechaRegistro
    }

    ACTIVOS {
        int Id PK
        string CodigoInventario
        string Tipo
        string Estado
        int UsuarioResponsableId FK
    }

    MANTENIMIENTOS {
        int Id PK
        int ActivoId FK
        string Tipo
        string Estado
        int ResponsableId FK
        datetime FechaProgramada
    }

    HISTORIAL_ACTIVOS {
        int Id PK
        int ActivoId FK
        int UsuarioId FK
        string CampoModificado
        string ValorAnterior
        string ValorNuevo
        datetime FechaRegistro
    }
```

## 8. Restricciones e integridad de datos

Se aplicarán las siguientes reglas para garantizar la consistencia de la información:

- Todas las entidades principales tendrán una clave primaria.
- Las relaciones entre entidades se implementarán mediante claves foráneas.
- Los correos electrónicos de usuarios serán únicos, aplicando una comparación que no distinga entre mayúsculas y minúsculas.
- Los códigos de inventario serán únicos y obligatorios.
- Los códigos de incidencia serán únicos y obligatorios.
- Los números de serie informados no deberán duplicarse. Se permitirán valores NULL cuando el número de serie no esté disponible.
- Los campos obligatorios no admitirán valores nulos.
- Los valores de estado, prioridad y tipo deberán validarse mediante valores controlados definidos para cada entidad.
- Las claves foráneas deberán preservar la integridad referencial entre los registros relacionados.
- No se permitirá eliminar físicamente incidencias que tengan registros históricos asociados.
- La eliminación o desactivación de usuarios y activos deberá considerar sus relaciones y registros históricos.
- Se priorizará la conservación de la trazabilidad mediante mecanismos de baja lógica o restricciones de eliminación cuando corresponda.
- Las operaciones de inserción, actualización y eliminación deberán preservar la consistencia de los datos.

## 9. Índices y rendimiento

Se definirán índices sobre los campos utilizados frecuentemente en consultas, filtros, búsquedas y relaciones entre entidades, con el objetivo de optimizar el rendimiento de la aplicación.

Índices previstos:

- Usuarios.Correo.
- Incidencias.Codigo.
- Incidencias.Estado.
- Incidencias.Prioridad.
- Incidencias.FechaCreacion.
- Incidencias.SolicitanteId.
- Incidencias.TecnicoId.
- Incidencias.CategoriaId.
- Activos.CodigoInventario.
- Activos.Estado.
- Activos.NumeroSerie.
- Activos.UsuarioResponsableId.
- HistorialIncidencias.IncidenciaId.
- HistorialIncidencias.UsuarioId.
- Mantenimientos.ActivoId.
- Mantenimientos.FechaProgramada.
- Mantenimientos.ResponsableId.

Las restricciones UNIQUE podrán generar índices automáticamente, por lo que se evitará crear índices duplicados o redundantes.

La definición final de los índices se realizará mediante Entity Framework Core, considerando las consultas y necesidades de rendimiento identificadas durante las pruebas de la aplicación.

## 10. Estrategia de migraciones

La evolución del esquema de la base de datos se administrará mediante migraciones de Entity Framework Core, manteniendo un historial versionado de los cambios realizados.

Las migraciones permitirán:

- Crear la estructura inicial de la base de datos.
- Incorporar nuevas entidades y atributos.
- Modificar relaciones, índices y restricciones.
- Mantener la evolución del esquema versionada junto con el código fuente.
- Aplicar cambios de forma controlada en los diferentes ambientes.
- Facilitar la trazabilidad y recuperación ante problemas durante la evolución del modelo de datos.

### 10.1. Gestión de migraciones

- Las migraciones se generarán mediante las herramientas de Entity Framework Core.
- Los archivos de migración se almacenarán en el repositorio Git.
- Cada migración deberá tener una descripción que identifique el cambio realizado.
- Se revisará el contenido de las migraciones antes de integrarlas a la rama principal.
- No se modificarán manualmente las migraciones que ya hayan sido aplicadas en ambientes compartidos.

### 10.2. Aplicación por ambientes

El proceso de aplicación seguirá el flujo Development, Testing y Production:

- **Development:** generación y aplicación inicial de migraciones durante el desarrollo.
- **Testing:** validación de las migraciones y de la compatibilidad con la aplicación.
- **Production:** aplicación controlada después de superar las validaciones y contar con un respaldo o mecanismo de recuperación apropiado.

### 10.3. Integración con CI/CD

El pipeline de GitHub Actions podrá incorporar tareas para validar la compilación, las pruebas y la consistencia de los cambios relacionados con la base de datos.

La aplicación de migraciones en ambientes superiores deberá realizarse mediante un proceso controlado, evitando ejecutar cambios destructivos sin revisión previa.

Los cambios de esquema deberán revisarse y validarse antes de aplicarse en ambientes superiores.

## 11. Ambientes de base de datos

Se establecerán tres ambientes independientes para administrar el ciclo de vida de la aplicación y su base de datos PostgreSQL.

| Ambiente | Propósito | Características |
|---|---|---|
| Development | Desarrollo y pruebas locales. | Base de datos local ejecutada mediante Docker Compose. Permitirá realizar cambios frecuentes en el modelo de datos y aplicar migraciones durante el desarrollo. |
| Testing | Validación funcional y técnica. | Base de datos aislada para ejecutar pruebas de integración, validar migraciones y comprobar la compatibilidad entre la API y PostgreSQL. |
| Production | Ejecución final de la aplicación. | Base de datos independiente destinada al funcionamiento de la aplicación, con controles de acceso, respaldos y aplicación controlada de migraciones. |

### 11.1. Configuración y aislamiento

- Cada ambiente utilizará su propia base de datos y cadena de conexión.
- Las cadenas de conexión se administrarán mediante variables de entorno y secretos.
- Los datos de Development y Testing estarán separados de los datos de Production.
- Las pruebas automatizadas no deberán modificar información de Production.
- Las configuraciones específicas de cada ambiente no se almacenarán directamente en el código fuente.

### 11.2. Gestión de datos de prueba

- Se utilizarán datos ficticios para las pruebas funcionales y de integración.
- No se incorporarán datos personales ni información confidencial de la empresa.
- Los datos de prueba podrán restablecerse cuando sea necesario repetir los escenarios de validación.
- Se evitará utilizar copias de información real de Production en los ambientes de prueba.

### 11.3. Protección de Production

- Se limitarán los permisos de acceso a la base de datos según las responsabilidades de cada componente.
- Se realizarán respaldos de acuerdo con las características del ambiente.
- Las migraciones se aplicarán después de su validación en los ambientes anteriores.
- Los cambios que puedan provocar pérdida de información requerirán revisión y un procedimiento de recuperación.
- Se verificará la conectividad y disponibilidad de la base de datos después de cada despliegue.

## 12. Consideraciones de seguridad

La seguridad de la base de datos y de la información administrada por la plataforma se establecerá mediante controles de autenticación, autorización, protección de credenciales, integridad y auditoría.

### 12.1. Protección de credenciales

- Las contraseñas de los usuarios se almacenarán mediante mecanismos seguros de hashing, utilizando ASP.NET Core Identity o una alternativa equivalente.
- No se almacenarán contraseñas en texto plano.
- Las credenciales de PostgreSQL se gestionarán mediante variables de entorno y secretos.
- Los secretos no se incluirán directamente en el código fuente ni en el repositorio Git.
- Se evitará registrar contraseñas, cadenas de conexión o tokens en los logs.

### 12.2. Autenticación y autorización

- Se implementará autenticación para identificar a los usuarios de la plataforma.
- Se establecerá control de acceso basado en roles.
- El administrador podrá gestionar usuarios, categorías, activos y configuraciones.
- El técnico de soporte podrá atender incidencias y registrar actividades de mantenimiento según sus permisos.
- El usuario solicitante podrá registrar solicitudes y consultar la información permitida.
- La API validará los permisos antes de permitir operaciones sobre los recursos.

### 12.3. Protección de la base de datos

- Se limitarán los permisos de acceso a PostgreSQL según las responsabilidades de cada componente.
- Las consultas se realizarán mediante Entity Framework Core y mecanismos parametrizados.
- Se utilizarán conexiones protegidas mediante TLS cuando la infraestructura y el ambiente lo requieran.
- Se validarán los datos recibidos por la API antes de procesarlos o almacenarlos.
- Se mantendrá la integridad referencial mediante claves foráneas y restricciones de la base de datos.

### 12.4. Auditoría y trazabilidad

- Se conservará el historial de cambios y actividades relacionadas con las incidencias.
- Se registrarán las operaciones relevantes realizadas por los usuarios.
- Se evitará exponer información sensible en logs y registros de auditoría.
- Se protegerá el historial de incidencias frente a eliminaciones que comprometan la trazabilidad.

### 12.5. Respaldo y recuperación

- Se mantendrán respaldos de acuerdo con las características y necesidades de cada ambiente.
- Se definirán procedimientos de recuperación ante fallos o pérdida de información.
- Se verificará la integridad de los respaldos mediante pruebas de restauración cuando corresponda.
- El acceso a los respaldos estará restringido a los responsables autorizados.

## 13. Consideraciones de implementación

El diseño de la base de datos será implementado mediante entidades C# y configuraciones de Entity Framework Core, siguiendo el enfoque Code First.

La implementación considerará los siguientes aspectos:

### 13.1. Modelo de datos y acceso

- Cada entidad del modelo lógico se representará mediante una clase C#.
- Se utilizará un contexto de datos (`DbContext`) para administrar las operaciones de acceso a PostgreSQL.
- Las relaciones, restricciones, índices y reglas de integridad se configurarán mediante Entity Framework Core.
- Se mantendrá una separación lógica de las responsabilidades relacionadas con usuarios, incidencias, historial, activos y mantenimientos.

### 13.2. Integración con la aplicación

- La base de datos se integrará con ASP.NET Core Web API mediante Entity Framework Core.
- La cadena de conexión se administrará mediante variables de entorno y configuración externa.
- La API será responsable de validar las operaciones y aplicar las reglas de negocio antes de persistir la información.
- Los cambios en el modelo de datos se gestionarán mediante migraciones versionadas.

### 13.3. Ejecución y despliegue

- PostgreSQL se ejecutará localmente mediante Docker Compose durante las primeras etapas de desarrollo.
- La API y la base de datos utilizarán una configuración que permita la comunicación entre los servicios.
- Se utilizarán volúmenes persistentes para conservar los datos de PostgreSQL durante la ejecución local.
- La configuración de cada ambiente se mantendrá separada.
- Posteriormente se evaluará el despliegue de la aplicación y su base de datos en la infraestructura definida para Microsoft Azure.

Las definiciones de este documento representan el modelo inicial y podrán ajustarse durante la implementación cuando las pruebas técnicas o funcionales lo justifiquen.