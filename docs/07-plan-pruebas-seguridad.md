# Plan de Pruebas y Seguridad – Plataforma ITSM & Asset Management DevOps

## 1. Introducción

El presente documento establece la estrategia de pruebas y controles de seguridad para la Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

Se definen los tipos de pruebas, herramientas, escenarios, criterios de aceptación y mecanismos de validación que se aplicarán durante el desarrollo y despliegue de la solución.

El objetivo es garantizar que la aplicación cumpla con los requisitos funcionales, técnicos y de seguridad establecidos en el diseño del proyecto.

## 2. Objetivos

- Validar el funcionamiento de los módulos de la plataforma.
- Comprobar la correcta integración entre frontend, backend y PostgreSQL.
- Verificar las reglas de negocio.
- Identificar errores antes de integrar cambios.
- Validar los procesos de contenerización y despliegue.
- Detectar vulnerabilidades en dependencias e imágenes Docker.
- Identificar configuraciones inseguras en Terraform.
- Comprobar los mecanismos de autenticación y autorización.
- Generar evidencias verificables de calidad y seguridad.

## 3. Estrategia general de pruebas

Las pruebas se ejecutarán progresivamente durante el desarrollo.

Se considerarán los siguientes niveles:

1. Pruebas unitarias.
2. Pruebas de integración.
3. Pruebas funcionales.
4. Pruebas de API.
5. Pruebas de base de datos.
6. Pruebas de contenedores.
7. Pruebas de infraestructura.
8. Pruebas de seguridad.
9. Pruebas de aceptación.

Las pruebas se ejecutarán inicialmente en el entorno local y posteriormente en los ambientes de validación disponibles.

## 4. Entorno y herramientas de pruebas

| Herramienta | Propósito |
|---|---|
| xUnit | Pruebas unitarias en .NET. |
| ASP.NET Core TestServer / WebApplicationFactory | Pruebas de integración de la API. |
| Swagger / OpenAPI | Documentación y exploración de endpoints. |
| Postman | Validación manual de API. |
| Docker | Validación de contenedores. |
| Docker Compose | Pruebas de integración de servicios. |
| Terraform | Validación de infraestructura como código. |
| Trivy | Análisis de vulnerabilidades. |
| Checkov | Análisis de seguridad de Terraform. |
| GitHub Actions | Automatización de pruebas. |
| Prometheus y Grafana | Supervisión técnica durante las pruebas. |

Las herramientas serán incorporadas según la etapa de implementación correspondiente.

## 5. Pruebas unitarias

Las pruebas unitarias verificarán el comportamiento individual de los componentes de la aplicación.

Se utilizará xUnit para implementar las pruebas automatizadas en C#.

### 5.1. Componentes a validar

- Servicios de usuarios.
- Servicios de incidencias.
- Servicios de activos.
- Servicios de mantenimiento.
- Validaciones de datos.
- Reglas de negocio.
- Cálculo de indicadores.

### 5.2. Escenarios de prueba

| Código | Escenario | Resultado esperado |
|---|---|---|
| PU-01 | Registrar incidencia con datos válidos | La operación es aceptada. |
| PU-02 | Registrar incidencia sin título | Se rechaza la operación. |
| PU-03 | Asignar técnico a una incidencia | Se registra el técnico responsable. |
| PU-04 | Cambiar estado de una incidencia | Se actualiza el estado según las reglas. |
| PU-05 | Registrar activo con código duplicado | Se rechaza el registro. |
| PU-06 | Registrar mantenimiento válido | Se almacena la actividad. |
| PU-07 | Calcular tiempo de resolución | Se obtiene el resultado esperado. |
| PU-08 | Consultar indicadores de activos | Se calculan los valores correctamente. |

## 6. Pruebas de integración

Las pruebas de integración verificarán la comunicación entre los diferentes componentes.

Se comprobará la integración entre:

- API y capa de aplicación.
- Capa de aplicación y dominio.
- Infraestructura y Entity Framework Core.
- Entity Framework Core y PostgreSQL.
- API y frontend.
- Aplicación y servicios ejecutados mediante Docker Compose.

### 6.1. Escenarios de prueba

| Código | Escenario | Resultado esperado |
|---|---|---|
| PI-01 | Conectar la API con PostgreSQL | Conexión exitosa. |
| PI-02 | Registrar una incidencia desde la API | Información persistida correctamente. |
| PI-03 | Consultar una incidencia registrada | Se obtiene la información almacenada. |
| PI-04 | Registrar historial de atención | Se conserva la actividad realizada. |
| PI-05 | Relacionar una incidencia con un activo | Se mantiene la relación correctamente. |
| PI-06 | Registrar mantenimiento de un activo | Se almacena y consulta el mantenimiento. |

## 7. Pruebas funcionales

Las pruebas funcionales verificarán que los módulos cumplan con el comportamiento definido en el diseño funcional.

### 7.1. Módulo de autenticación

- Inicio de sesión con credenciales válidas.
- Rechazo de credenciales incorrectas.
- Validación de usuarios inactivos.
- Restricción de acceso según roles.

### 7.2. Módulo Help Desk

- Registro de incidencias.
- Clasificación por categoría.
- Asignación de prioridad.
- Asignación de técnico.
- Actualización de estados.
- Registro de comentarios.
- Consulta de historial.
- Cierre de incidencias.

### 7.3. Módulo de activos

- Registro de activos.
- Validación de código de inventario.
- Consulta de inventario.
- Actualización de información.
- Asignación de responsables.
- Cambio de estado.

### 7.4. Módulo de mantenimiento

- Registro de mantenimiento.
- Asociación con un activo.
- Actualización del estado.
- Registro de actividades realizadas.
- Consulta del historial.

### 7.5. Módulo de reportes

- Consulta de incidencias por estado.
- Consulta de incidencias por prioridad.
- Consulta de incidencias por técnico.
- Cálculo del tiempo promedio de resolución.
- Consulta de activos por estado.
- Consulta de mantenimientos pendientes.

## 8. Pruebas de API

Se validarán los endpoints REST mediante Postman y Swagger/OpenAPI.

Se comprobarán:

- Métodos HTTP permitidos.
- Estructura de solicitudes y respuestas.
- Códigos de estado HTTP.
- Validación de campos obligatorios.
- Respuestas ante recursos inexistentes.
- Manejo de errores.
- Autenticación y autorización.
- Persistencia de los datos.

### 8.1. Escenarios principales

| Código | Escenario | Resultado esperado |
|---|---|---|
| PA-01 | Solicitud GET válida | Respuesta HTTP 200. |
| PA-02 | Registro POST exitoso | Respuesta HTTP 201. |
| PA-03 | Solicitud con datos inválidos | Respuesta HTTP 400. |
| PA-04 | Acceso sin autenticación | Respuesta HTTP 401 cuando el endpoint esté protegido. |
| PA-05 | Acceso sin permisos | Respuesta HTTP 403. |
| PA-06 | Consulta de recurso inexistente | Respuesta HTTP 404. |
| PA-07 | Registro duplicado | Respuesta HTTP 409 cuando corresponda. |

## 9. Pruebas de base de datos

Se comprobará la integridad y consistencia de la información almacenada en PostgreSQL.

Validaciones:

- Creación correcta del esquema.
- Ejecución de migraciones.
- Integridad de claves primarias.
- Integridad de claves foráneas.
- Restricciones de unicidad.
- Validación de campos obligatorios.
- Persistencia de relaciones.
- Consultas y filtros.
- Conservación del historial.

Los escenarios incluirán el intento de registrar códigos de inventario duplicados, correos electrónicos repetidos y relaciones con registros inexistentes.

## 10. Pruebas de contenedores y Kubernetes

Se validará que la aplicación pueda ejecutarse correctamente en contenedores.

### 10.1. Pruebas Docker

- Construcción de la imagen.
- Inicio del contenedor.
- Disponibilidad de la API.
- Configuración mediante variables de entorno.
- Comunicación con PostgreSQL.
- Persistencia de datos mediante volúmenes.
- Manejo de errores de inicio.

### 10.2. Pruebas Docker Compose

- Inicio coordinado de servicios.
- Comunicación entre contenedores.
- Disponibilidad de dependencias.
- Persistencia de información.
- Reinicio de servicios.

### 10.3. Pruebas Kubernetes

- Creación de deployments.
- Estado de pods.
- Exposición de servicios.
- Variables de configuración.
- Uso de ConfigMaps y Secrets.
- Comprobaciones de salud.
- Límites y solicitudes de recursos.
- Recuperación ante fallos de contenedores.

## 11. Pruebas de infraestructura como código

Terraform será validado antes de aprovisionar recursos.

Comprobaciones previstas:

- Inicialización correcta.
- Validación de sintaxis.
- Formato de archivos.
- Validación de configuración.
- Revisión del plan de ejecución.
- Verificación de variables y parámetros.
- Separación de configuraciones por ambiente.
- Reutilización de módulos.

Comandos previstos:

```bash
terraform fmt -check -recursive
terraform validate
terraform plan
```

La ejecución de `terraform plan` permitirá revisar los cambios propuestos antes de aplicar cualquier modificación a la infraestructura.

No se ejecutará `terraform apply` sin revisar previamente los recursos y costos asociados.

## 12. Pruebas de seguridad

La seguridad será validada durante el desarrollo y en los procesos automatizados.

### 12.1. Seguridad de autenticación

- Hashing seguro de contraseñas.
- Rechazo de credenciales incorrectas.
- Validación de tokens cuando se utilice JWT.
- Control de sesiones y expiración según el mecanismo implementado.
- Restricción de endpoints protegidos.

### 12.2. Seguridad de autorización

- Acceso permitido según el rol.
- Restricción de operaciones administrativas.
- Protección de información de otros usuarios.
- Validación de permisos en el backend.

### 12.3. Seguridad de datos

- Uso de consultas parametrizadas.
- Validación de entradas.
- Protección de credenciales.
- Uso de conexiones seguras en ambientes desplegados.
- Evitar exposición de información sensible en logs.

### 12.4. Seguridad de infraestructura

- Revisión de permisos.
- Configuración de red.
- Protección de secretos.
- Revisión de configuraciones de Kubernetes.
- Control de acceso a recursos Azure.

## 13. Análisis automatizado con Trivy

Trivy será utilizado para detectar vulnerabilidades en imágenes de contenedores y componentes compatibles.

Se analizarán:

- Imágenes Docker.
- Paquetes del sistema operativo.
- Dependencias de aplicación compatibles.
- Archivos de configuración soportados.

Los resultados permitirán identificar vulnerabilidades y priorizar su corrección según severidad y contexto.

La ejecución de los análisis se integrará progresivamente en GitHub Actions.

## 14. Análisis de infraestructura con Checkov

Checkov será utilizado para analizar los archivos Terraform.

Se buscarán configuraciones que puedan representar riesgos de seguridad, incumplimiento de buenas prácticas o exposición innecesaria de recursos.

Los resultados se utilizarán para corregir las configuraciones antes de aprovisionar infraestructura.

## 15. Integración de pruebas en CI/CD

GitHub Actions permitirá ejecutar las validaciones de forma automatizada.

Flujo previsto:

1. Recepción de cambios en el repositorio.
2. Restauración de dependencias.
3. Compilación de la solución.
4. Ejecución de pruebas unitarias.
5. Ejecución de pruebas de integración cuando corresponda.
6. Análisis de seguridad.
7. Construcción de imágenes Docker.
8. Análisis de imágenes con Trivy.
9. Validación de Terraform.
10. Análisis de Terraform con Checkov.
11. Generación de resultados y evidencias.
12. Autorización del despliegue según el ambiente.

Los workflows deberán permitir identificar las validaciones aprobadas y fallidas.

## 16. Criterios de aceptación

Se considerará que una funcionalidad cumple los criterios de calidad cuando:

- Cumpla el comportamiento definido en el diseño funcional.
- Valide correctamente los datos de entrada.
- Mantenga la integridad de la información.
- Respete los permisos de acceso.
- No presente errores críticos conocidos.
- Supere las pruebas automatizadas aplicables.
- Genere respuestas HTTP apropiadas.
- Mantenga trazabilidad de las operaciones relevantes.

Para la solución completa se considerará adicionalmente:

- Compilación exitosa.
- Pruebas automatizadas ejecutadas.
- Contenedores funcionales.
- Integración con PostgreSQL.
- Validaciones de infraestructura aprobadas.
- Análisis de seguridad ejecutados.
- Evidencias de los resultados obtenidos.

## 17. Registro de resultados y evidencias

Los resultados de las pruebas se documentarán mediante registros y evidencias verificables.

| Elemento | Evidencia |
|---|---|
| Pruebas unitarias | Resultados de ejecución de xUnit. |
| Pruebas de integración | Resultados de pruebas con PostgreSQL y API. |
| Pruebas funcionales | Capturas de las funcionalidades verificadas. |
| Pruebas de API | Colecciones y resultados de Postman. |
| Pruebas Docker | Salida de construcción y ejecución de contenedores. |
| Pruebas Kubernetes | Estado de pods, deployments y servicios. |
| Terraform | Resultados de fmt, validate y plan. |
| Trivy | Reporte de vulnerabilidades. |
| Checkov | Reporte de análisis Terraform. |
| CI/CD | Ejecuciones y resultados de GitHub Actions. |

Los resultados deberán reflejar las pruebas realmente ejecutadas, diferenciando escenarios planificados de escenarios implementados y validados.

## 18. Gestión de defectos

Los defectos identificados durante las pruebas se registrarán en el backlog del proyecto.

Cada defecto deberá incluir:

- Identificador.
- Descripción.
- Componente afectado.
- Prioridad.
- Pasos para reproducirlo.
- Resultado esperado.
- Resultado obtenido.
- Estado de resolución.

La corrección de defectos será seguida mediante Jira y se verificará nuevamente mediante las pruebas correspondientes.

## 19. Consideraciones finales

El plan de pruebas y seguridad establece los mecanismos necesarios para validar la calidad funcional, técnica y de seguridad de la plataforma.

La estrategia integra pruebas automatizadas, validaciones manuales, análisis de vulnerabilidades y controles de infraestructura.

Las pruebas se incorporarán progresivamente al ciclo de desarrollo y a los workflows CI/CD, generando evidencias verificables que permitan demostrar el cumplimiento de los objetivos del proyecto.