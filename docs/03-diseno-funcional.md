# Diseño Funcional de la Plataforma ITSM & Asset Management DevOps

## 1. Introducción

El presente documento describe el diseño funcional de la Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

Se establecen los módulos funcionales, perfiles de usuario, responsabilidades, casos de uso y flujos de trabajo que permitirán definir el comportamiento esperado de la solución.

La plataforma estará orientada a centralizar la gestión de solicitudes de soporte técnico, incidencias, activos tecnológicos y actividades de mantenimiento, proporcionando trazabilidad y herramientas de seguimiento.

## 2. Objetivo del diseño funcional

Definir cómo interactuarán los usuarios con la plataforma y cómo se ejecutarán los procesos principales de gestión de servicios TI y activos tecnológicos.

Los objetivos específicos son:

- Establecer los perfiles de usuario y sus responsabilidades.
- Definir las funcionalidades principales de cada módulo.
- Describir los casos de uso del sistema.
- Documentar los flujos de atención de incidencias y solicitudes.
- Establecer las reglas de negocio y validaciones funcionales.
- Definir la relación entre incidencias, activos y mantenimientos.

## 3. Perfiles de usuario

La plataforma contará con los siguientes perfiles:

### 3.1. Administrador

Responsable de la configuración y administración general de la plataforma.

Funciones principales:

- Gestionar usuarios y roles.
- Administrar permisos de acceso.
- Consultar y gestionar incidencias.
- Administrar el inventario de activos.
- Consultar reportes e indicadores.
- Supervisar las actividades registradas en la plataforma.

### 3.2. Técnico de soporte

Responsable de atender las incidencias y solicitudes asignadas.

Funciones principales:

- Consultar incidencias asignadas.
- Actualizar el estado de atención.
- Registrar comentarios y actividades realizadas.
- Asociar incidencias con activos tecnológicos.
- Registrar información de diagnóstico y solución.
- Consultar el historial de atención.

### 3.3. Usuario solicitante

Responsable de registrar solicitudes e incidencias relacionadas con los servicios tecnológicos.

Funciones principales:

- Registrar incidencias y solicitudes.
- Consultar el estado de sus solicitudes.
- Revisar el historial de atención.
- Agregar comentarios o información adicional.
- Consultar los detalles de sus solicitudes.

## 4. Módulos funcionales

### 4.1. Módulo de autenticación y usuarios

Permitirá controlar el acceso a la plataforma mediante credenciales y permisos asociados a los perfiles definidos.

Funcionalidades:

- Inicio y cierre de sesión.
- Validación de credenciales.
- Administración de usuarios.
- Asignación de roles.
- Control de acceso según permisos.

### 4.2. Módulo Help Desk y Mesa de Ayuda

Permitirá registrar, clasificar, asignar y realizar seguimiento de las incidencias y solicitudes de soporte técnico.

Funcionalidades:

- Registro de incidencias y solicitudes.
- Clasificación por categoría.
- Asignación de prioridad.
- Asignación de técnico responsable.
- Actualización de estados.
- Registro de comentarios.
- Historial de actividades.
- Consulta de solicitudes pendientes y vencidas.
- Registro de fechas de atención y resolución.

Estados considerados:

- Abierto.
- Asignado.
- En proceso.
- Resuelto.
- Cerrado.

### 4.3. Módulo de gestión de activos tecnológicos

Permitirá mantener un inventario centralizado de los equipos y recursos tecnológicos administrados por el área de TI.

Funcionalidades:

- Registro de activos tecnológicos.
- Edición de información de activos.
- Consulta y búsqueda de activos.
- Registro de código de inventario.
- Registro de número de serie.
- Registro de marca, modelo y características.
- Asociación con usuarios responsables.
- Asociación con áreas y ubicaciones.
- Consulta del estado del activo.
- Historial de incidencias relacionadas.

Tipos de activos considerados:

- Computadoras de escritorio.
- Laptops.
- Impresoras.
- Servidores.
- Equipos de red.
- Otros dispositivos tecnológicos.

Estados de los activos:

- Disponible.
- Asignado.
- En mantenimiento.
- De baja.

### 4.4. Módulo de mantenimiento

Permitirá registrar y consultar las actividades de mantenimiento realizadas o pendientes sobre los activos tecnológicos.

Funcionalidades:

- Registro de mantenimientos.
- Asociación del mantenimiento con un activo.
- Registro del tipo de mantenimiento.
- Registro de fecha programada y fecha de ejecución.
- Descripción de las actividades realizadas.
- Registro de observaciones.
- Consulta del historial de mantenimiento.
- Identificación de mantenimientos pendientes.

### 4.5. Módulo de reportes e indicadores

Permitirá consultar información consolidada para facilitar el seguimiento y la toma de decisiones en la gestión de servicios TI.

Indicadores de Help Desk:

- Total de incidencias y solicitudes.
- Incidencias agrupadas por estado.
- Incidencias agrupadas por prioridad.
- Incidencias por técnico responsable.
- Tiempo promedio de resolución.
- Porcentaje de incidencias resueltas.
- Solicitudes pendientes y vencidas.

Indicadores de activos:

- Total de activos registrados.
- Activos agrupados por estado.
- Activos por tipo y ubicación.
- Mantenimientos pendientes.
- Historial de mantenimiento.
- Problemas recurrentes por equipo.

Los indicadores funcionales de este módulo estarán orientados a la gestión del servicio de TI. Se diferenciarán de los indicadores técnicos de infraestructura que serán implementados mediante Prometheus y Grafana.

## 5. Casos de uso principales

### CU-01. Iniciar sesión

**Actor:** Administrador, técnico de soporte o usuario solicitante.

**Descripción:** El usuario ingresa sus credenciales para acceder a la plataforma.

**Flujo principal:**

1. El usuario accede a la pantalla de inicio de sesión.
2. Ingresa su usuario y contraseña.
3. El sistema valida las credenciales.
4. El sistema identifica el perfil del usuario.
5. El sistema permite el acceso a las funcionalidades autorizadas.

**Resultado esperado:** El usuario accede a la plataforma según sus permisos.

### CU-02. Registrar una incidencia o solicitud

**Actor:** Usuario solicitante.

**Descripción:** El usuario registra una nueva incidencia o solicitud de soporte.

**Flujo principal:**

1. El usuario ingresa al módulo Help Desk.
2. Selecciona la opción de registrar solicitud.
3. Ingresa el título y la descripción.
4. Selecciona la categoría y prioridad.
5. Opcionalmente, selecciona el activo tecnológico afectado.
6. El sistema valida los datos ingresados.
7. El sistema registra la solicitud con estado Abierto.
8. El sistema genera un identificador único.

**Resultado esperado:** La solicitud queda registrada y disponible para su atención.

### CU-03. Asignar una incidencia

**Actor:** Administrador.

**Descripción:** El administrador asigna una incidencia a un técnico de soporte.

**Flujo principal:**

1. El administrador consulta las solicitudes abiertas.
2. Selecciona una incidencia.
3. Revisa su descripción, categoría y prioridad.
4. Selecciona al técnico responsable.
5. Confirma la asignación.
6. El sistema registra el responsable y la fecha de asignación.
7. El estado cambia a Asignado.

**Resultado esperado:** La incidencia queda asignada a un técnico responsable.

### CU-04. Atender una incidencia

**Actor:** Técnico de soporte.

**Descripción:** El técnico realiza la atención de una incidencia asignada.

**Flujo principal:**

1. El técnico consulta sus incidencias asignadas.
2. Selecciona una incidencia.
3. Inicia la atención.
4. El sistema actualiza el estado a En proceso.
5. El técnico registra actividades y comentarios.
6. El técnico documenta el diagnóstico y la solución.
7. El técnico marca la incidencia como Resuelto.
8. El sistema registra la fecha de resolución.

**Resultado esperado:** La incidencia queda resuelta con su historial de atención.

### CU-05. Cerrar una incidencia

**Actor:** Administrador o usuario autorizado.

**Descripción:** Se confirma el cierre de una incidencia previamente resuelta.

**Flujo principal:**

1. El usuario autorizado consulta las incidencias resueltas.
2. Selecciona una incidencia.
3. Revisa la información de atención.
4. Confirma el cierre.
5. El sistema cambia el estado a Cerrado.
6. El sistema registra la fecha de cierre.

**Resultado esperado:** La incidencia queda cerrada y conserva su historial.

### CU-06. Registrar un activo tecnológico

**Actor:** Administrador.

**Descripción:** El administrador incorpora un equipo al inventario tecnológico.

**Flujo principal:**

1. El administrador ingresa al módulo de activos.
2. Selecciona la opción de registrar activo.
3. Ingresa el código de inventario.
4. Registra el tipo, marca, modelo y número de serie.
5. Registra el área, ubicación y responsable, cuando corresponda.
6. Selecciona el estado inicial.
7. El sistema valida los datos.
8. El sistema registra el activo.

**Resultado esperado:** El activo queda incorporado al inventario.

### CU-07. Registrar un mantenimiento

**Actor:** Administrador o técnico autorizado.

**Descripción:** Se registra una actividad de mantenimiento asociada a un activo.

**Flujo principal:**

1. El usuario accede al módulo de mantenimiento.
2. Selecciona el activo correspondiente.
3. Registra el tipo de mantenimiento.
4. Ingresa la fecha y descripción de la actividad.
5. Registra observaciones, cuando corresponda.
6. El sistema almacena el registro.
7. El mantenimiento queda disponible en el historial del activo.

**Resultado esperado:** La actividad de mantenimiento queda registrada y asociada al activo.

### CU-08. Consultar reportes e indicadores

**Actor:** Administrador.

**Descripción:** El administrador consulta información consolidada de la operación de TI.

**Flujo principal:**

1. El administrador ingresa al módulo de reportes.
2. Selecciona el tipo de indicador.
3. El sistema consulta la información registrada.
4. El sistema calcula los indicadores correspondientes.
5. El sistema presenta los resultados mediante tablas y visualizaciones.

**Resultado esperado:** El administrador obtiene información para analizar la gestión de servicios TI y activos tecnológicos.

## 6. Flujos de trabajo

### 6.1. Flujo de atención de incidencias

```mermaid
flowchart TD
    A[Usuario registra incidencia] --> B[Estado: Abierto]
    B --> C[Administrador revisa solicitud]
    C --> D[Asignación a técnico]
    D --> E[Estado: Asignado]
    E --> F[Técnico inicia atención]
    F --> G[Estado: En proceso]
    G --> H[Diagnóstico y solución]
    H --> I[Estado: Resuelto]
    I --> J[Confirmación de cierre]
    J --> K[Estado: Cerrado]
```

### 6.2. Flujo de gestión de activos

```mermaid
flowchart TD
    A[Registro de activo] --> B[Validación de información]
    B --> C[Activo disponible]
    C --> D[Asignación a usuario o área]
    D --> E[Activo asignado]
    E --> F[Incidencia o mantenimiento]
    F --> G[Registro de actividad]
    G --> H[Actualización del historial]
    H --> I[Consulta del estado del activo]
```

### 6.3. Flujo de mantenimiento

```mermaid
flowchart TD
    A[Identificación de necesidad] --> B[Programación de mantenimiento]
    B --> C[Mantenimiento pendiente]
    C --> D[Ejecución de actividad]
    D --> E[Registro de trabajo realizado]
    E --> F[Actualización del historial]
    F --> G[Finalización del mantenimiento]
```

## 7. Reglas de negocio

### 7.1. Reglas de incidencias y solicitudes

- Cada incidencia tendrá un identificador único.
- Toda incidencia deberá registrar un título, descripción, categoría y prioridad.
- Toda incidencia nueva se registrará con estado Abierto.
- Una incidencia asignada deberá tener un técnico responsable.
- Los cambios de estado deberán conservar un historial de actividades.
- Una incidencia resuelta deberá contar con información de la solución.
- Las fechas de creación, asignación, resolución y cierre deberán conservarse cuando correspondan.
- Una incidencia podrá estar asociada a un activo tecnológico.

### 7.2. Reglas de activos tecnológicos

- Cada activo deberá contar con un código de inventario único.
- El número de serie no deberá duplicarse cuando se encuentre informado.
- Todo activo deberá tener un tipo y una descripción básica.
- Los activos podrán estar disponibles, asignados, en mantenimiento o de baja.
- Los cambios de responsable y estado deberán poder consultarse en el historial.
- Un activo podrá estar relacionado con múltiples incidencias y mantenimientos.

### 7.3. Reglas de mantenimiento

- Todo mantenimiento deberá estar asociado a un activo.
- Se deberá registrar el tipo y la descripción del mantenimiento.
- Los mantenimientos programados deberán conservar su fecha prevista.
- Los mantenimientos ejecutados deberán registrar la fecha de ejecución y las actividades realizadas.
- El historial de mantenimiento no deberá perderse cuando cambie el estado del activo.

### 7.4. Reglas de acceso

- Los usuarios deberán autenticarse para acceder a las funcionalidades protegidas.
- Cada perfil tendrá permisos definidos.
- Los usuarios solicitantes solo podrán consultar sus propias solicitudes.
- Los técnicos podrán consultar y gestionar las incidencias que tengan asignadas, según sus permisos.
- Los administradores tendrán acceso a las funciones de administración y supervisión.

## 8. Validaciones funcionales

La plataforma deberá considerar las siguientes validaciones:

- Campos obligatorios en formularios.
- Formatos válidos para fechas y datos de registro.
- Unicidad de códigos de inventario.
- Validación de credenciales de acceso.
- Control de permisos según el perfil.
- Validación de transiciones permitidas entre estados.
- Verificación de existencia de activos y usuarios antes de establecer relaciones.
- Prevención de registros incompletos o inconsistentes.

## 9. Relación entre módulos

Los módulos estarán relacionados para mantener la trazabilidad de las operaciones:

- Los usuarios podrán registrar incidencias y solicitudes.
- Las incidencias podrán asociarse a activos tecnológicos.
- Los técnicos atenderán las incidencias asignadas.
- Los activos podrán tener múltiples registros de mantenimiento.
- Los reportes consolidarán información de incidencias, activos y mantenimientos.
- La autenticación y autorización controlarán el acceso a todos los módulos.

## 10. Consideraciones de implementación

El diseño funcional será utilizado como referencia para el desarrollo de la aplicación y la definición de sus componentes técnicos.

La implementación se realizará mediante una arquitectura modular monolítica basada en ASP.NET Core Web API, C# y PostgreSQL.

La solución deberá permitir:

- Separación de responsabilidades entre módulos.
- Validación de reglas de negocio en la aplicación.
- Persistencia de información mediante Entity Framework Core.
- Exposición de funcionalidades mediante API REST.
- Integración con una interfaz web.
- Configuración mediante variables de entorno y secretos.
- Contenerización mediante Docker.
- Despliegue automatizado mediante pipelines CI/CD.
- Monitoreo técnico mediante Prometheus y Grafana.

Las funcionalidades descritas representan el comportamiento esperado del sistema y serán verificadas progresivamente durante las etapas de desarrollo y pruebas.
