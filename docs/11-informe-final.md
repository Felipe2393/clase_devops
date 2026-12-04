# Informe Final
## Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure

**Modalidad:** Proyecto individual  
**Autor:** Reyes Sanchez, Felipe Santiago  
**Programa:** Diplomado DevOps  
**Institución:** DMC INSTITUTE  
**Docente:** Brandon Araujo  
**Fecha:** 04 de diciembre de 2026

---

# Resumen ejecutivo

El presente proyecto desarrolla una plataforma de gestión de servicios de tecnología de información (ITSM) orientada a centralizar la administración de incidencias, activos tecnológicos y mantenimientos preventivos y correctivos.

La propuesta responde a una problemática habitual en las áreas de soporte de TI: la recepción de solicitudes mediante distintos canales, como llamadas telefónicas, correos electrónicos y mensajería, sin un sistema centralizado que permita registrar, asignar, priorizar y realizar seguimiento de los casos.

La solución implementada utiliza ASP.NET Core Web API con C# y .NET 10, PostgreSQL y Entity Framework Core. La aplicación incorpora una interfaz web para consultar indicadores y administrar incidencias, activos y mantenimientos.

Desde el enfoque DevOps, se implementó la contenerización mediante Docker y Docker Compose, la ejecución local sobre Kubernetes mediante Minikube, un flujo de integración continua con GitHub Actions y monitoreo técnico con Prometheus y Grafana. Asimismo, se definió infraestructura como código con Terraform y se validó su configuración.

La solución fue desplegada en Microsoft Azure mediante Azure Container Apps, utilizando una imagen de la API almacenada en Azure Container Registry (ACR). La persistencia de datos se configuró en Azure Database for PostgreSQL Flexible Server. Se verificó la disponibilidad de la aplicación mediante solicitudes HTTP y se comprobó la conexión con la base de datos en la nube.

Desde el enfoque DevOps, se implementó la contenerización con Docker y Docker Compose, se validó la ejecución local de Kubernetes mediante Minikube, se configuró un flujo de integración continua con GitHub Actions y se incorporó monitoreo técnico mediante Prometheus y Grafana. También se preparó y validó la configuración de Terraform. Su estado contempla recursos de Azure, aunque la administración de la Container App no está integrada en Terraform.

Los resultados demuestran la ejecución de los módulos funcionales de incidencias, activos y mantenimientos, el despliegue cloud de la API, la persistencia en PostgreSQL, la compilación satisfactoria de la solución, las pruebas automatizadas y la ejecución exitosa de los workflows de GitHub Actions. La integración continua implementada no realiza por sí misma el despliegue automático de la API en Azure.

Palabras clave: DevOps, ITSM, Help Desk, gestión de activos, Docker, Kubernetes, Terraform, Microsoft Azure, Azure Container Apps, PostgreSQL, CI/CD, Prometheus y Grafana.

---

# 1. Introducción

## 1.1. Contexto

Las áreas de tecnología de información necesitan mecanismos que permitan administrar de forma organizada las solicitudes de soporte, los incidentes que afectan a los usuarios y los recursos tecnológicos utilizados por una organización.

Cuando estos procesos se gestionan mediante canales independientes, la información puede quedar dispersa, dificultando el seguimiento de las solicitudes, la asignación de responsables, la medición de tiempos de atención y el control del inventario tecnológico.

La incorporación de una plataforma ITSM permite centralizar estos procesos y generar información útil para mejorar la operación del área de TI.

## 1.2. Planteamiento del problema

La problemática que origina este proyecto corresponde a un escenario en el que las solicitudes de soporte técnico se reciben mediante llamadas telefónicas, correos electrónicos y mensajes de WhatsApp, sin una herramienta centralizada para administrar los tickets.

Esta situación presenta dificultades como:

- Falta de trazabilidad de las solicitudes.
- Ausencia de un historial centralizado de atención.
- Dificultad para identificar prioridades y responsables.
- Limitaciones para conocer el estado de cada incidencia.
- Falta de integración entre la atención de soporte y el inventario tecnológico.
- Dificultad para generar indicadores de gestión.

## 1.3. Propuesta de solución

Se propone desarrollar una plataforma web ITSM que integre tres componentes funcionales principales:

1. **Gestión de incidencias:** registro, categorización, asignación, seguimiento y cierre de incidencias.
2. **Gestión de activos tecnológicos:** registro y consulta de equipos, características, responsables y estado.
3. **Gestión de mantenimientos:** planificación, actualización y seguimiento de actividades preventivas y correctivas.

La solución se complementa con prácticas DevOps para facilitar la construcción, validación, ejecución, despliegue local y supervisión de la aplicación.

## 1.4. Organización del informe

El informe presenta el problema, los objetivos, la planificación, el diseño de la arquitectura, la implementación de la plataforma, las herramientas DevOps utilizadas, las pruebas realizadas y los resultados obtenidos. Finalmente, se incluyen las conclusiones, recomendaciones y evidencias técnicas.

---

# 2. Descripción del proyecto

## 2.1. Objetivo general

Diseñar e implementar una plataforma de gestión de servicios de TI y activos tecnológicos, incorporando prácticas y herramientas DevOps para automatizar la construcción, validación, ejecución y monitoreo de la solución.

## 2.2. Objetivos específicos

- Implementar un módulo de Help Desk para registrar y administrar incidencias.
- Desarrollar un módulo de gestión de activos tecnológicos.
- Incorporar el registro y seguimiento de mantenimientos.
- Implementar indicadores funcionales para consultar el estado de la operación.
- Contenerizar la aplicación mediante Docker.
- Ejecutar la solución en un entorno local de Kubernetes.
- Definir infraestructura como código utilizando Terraform.
- Automatizar la integración continua mediante GitHub Actions.
- Incorporar monitoreo técnico mediante Prometheus y Grafana.
- Ejecutar pruebas de compilación y validación funcional.

## 2.3. Alcance

El alcance implementado comprende una aplicación web con backend desarrollado en ASP.NET Core Web API, persistencia de datos en PostgreSQL y una interfaz web para consultar la información.

Se incluyen los módulos de usuarios, categorías, incidencias, activos tecnológicos y mantenimientos. También se incluyen la contenerización, la configuración de Kubernetes local, el flujo de integración continua y el monitoreo de métricas técnicas.

La infraestructura de nube se documenta mediante Terraform, cuya configuración fue inicializada, formateada y validada. El aprovisionamiento de recursos en Azure no forma parte de los resultados ejecutados.

## 2.4. Limitaciones

El proyecto presenta las siguientes limitaciones:

- La ejecución de Kubernetes se realizó mediante Minikube en un entorno local, no mediante AKS.
- No se realizó un despliegue de la aplicación en Azure.
- La solución no incorpora todavía autenticación y autorización completas.
- La suite automatizada cuenta con una prueba unitaria inicial, por lo que se requiere ampliar la cobertura.
- La demostración publicada en GitHub Pages utiliza datos académicos ficticios y no está conectada a la base de datos local.
- La solución constituye un prototipo académico y requiere controles adicionales antes de utilizarse en un entorno productivo.

---

# 3. Organización y planificación del proyecto

## 3.1. Organización del equipo

El proyecto se desarrolló bajo modalidad individual. El estudiante asumió las responsabilidades de análisis, planificación, diseño funcional, desarrollo backend, integración de base de datos, configuración de infraestructura, automatización, pruebas y documentación.

## 3.2. Gestión del proyecto

La planificación se organizó mediante documentación de alcance, backlog, historias de usuario, diseño funcional, diseño técnico y planificación de infraestructura.

El repositorio Git permitió mantener el control de versiones y registrar los cambios realizados durante el desarrollo.

## 3.3. Backlog

El backlog se estructuró considerando las funcionalidades principales de la plataforma y las actividades técnicas necesarias para su implementación. Se contemplaron tareas de análisis, desarrollo de módulos, persistencia de datos, contenerización, automatización, monitoreo y documentación.

## 3.4. Cronograma

El trabajo se organizó en las siguientes etapas:

1. Análisis del problema y definición del proyecto.
2. Diseño funcional, técnico y de base de datos.
3. Desarrollo de la API y módulos funcionales.
4. Integración con PostgreSQL.
5. Desarrollo de la interfaz web.
6. Contenerización mediante Docker.
7. Configuración y validación de Kubernetes local.
8. Automatización de integración continua.
9. Implementación de monitoreo.
10. Validación, recopilación de evidencias y elaboración del informe final.

## 3.5. Herramientas de gestión y colaboración

- Visual Studio Code para edición y desarrollo.
- Git para control de versiones.
- GitHub para almacenamiento del repositorio y automatización.
- Jira como herramienta considerada para la organización del backlog.
- Ubuntu mediante WSL para ejecutar comandos y herramientas de desarrollo.

---

# 4. Diseño y arquitectura de la solución

## 4.1. Arquitectura general

La solución utiliza una arquitectura modular monolítica. Los componentes funcionales se encuentran organizados en una única aplicación backend, separada internamente en capas para facilitar el mantenimiento y la evolución del sistema.

La arquitectura está compuesta por:

- **Frontend:** interfaz web desarrollada con HTML, CSS y JavaScript.
- **Backend:** API REST desarrollada con ASP.NET Core Web API y C#.
- **Capa de aplicación:** servicios y reglas de aplicación.
- **Dominio:** entidades y conceptos principales del negocio.
- **Infraestructura:** persistencia y acceso a datos mediante Entity Framework Core.
- **Base de datos:** PostgreSQL.
- **Contenedores:** Docker y Docker Compose.
- **Orquestación local:** Kubernetes mediante Minikube.
- **Integración continua:** GitHub Actions.
- **Monitoreo:** Prometheus y Grafana.
- **Infraestructura como código:** Terraform, con definición de recursos previstos para Microsoft Azure.

La arquitectura permite ejecutar y validar los componentes principales en un entorno local, manteniendo una separación entre la aplicación y las herramientas de infraestructura.

## 4.2. Arquitectura de software

La solución se organiza en los siguientes proyectos:

| Proyecto | Responsabilidad |
|---|---|
| ITSM.Domain | Entidades y reglas del dominio |
| ITSM.Application | Servicios y lógica de aplicación |
| ITSM.Infrastructure | Persistencia, repositorios e integración con PostgreSQL |
| ITSM.API | Controladores, endpoints y exposición de la API |
| ITSM.Tests | Pruebas automatizadas |

Esta organización aplica separación de responsabilidades y facilita el mantenimiento del código.

La aplicación utiliza Entity Framework Core como ORM para gestionar la persistencia y las migraciones de base de datos.

## 4.3. Diseño funcional

### 4.3.1. Gestión de usuarios

Permite registrar y consultar usuarios del sistema, asociándolos con roles como Administrador, Técnico y Solicitante.

La aplicación almacena contraseñas mediante un mecanismo de hash. Sin embargo, el flujo completo de autenticación y autorización todavía requiere implementación.

### 4.3.2. Help Desk y gestión de incidencias

Permite registrar incidencias, asociarlas con categorías, definir prioridades y asignarlas a técnicos.

Se implementó un ciclo de atención que contempla estados como Abierto, Asignado, En proceso, Resuelto y Cerrado.

También se registra el historial de cambios de estado y asignación para conservar la trazabilidad de la atención.

### 4.3.3. Gestión de activos tecnológicos

Permite registrar y consultar equipos tecnológicos, incluyendo código de activo, tipo, marca, modelo, número de serie, características, ubicación, estado y responsable asociado.

El sistema permite consultar el inventario y relacionar los activos con los usuarios responsables.

### 4.3.4. Gestión de mantenimientos

Permite registrar mantenimientos preventivos y correctivos asociados a activos tecnológicos.

Se contemplan estados como Pendiente, En proceso, Realizado y Cancelado, además de fechas programadas, fechas de realización, responsables y observaciones.

### 4.3.5. Indicadores y panel principal

La interfaz web incorpora indicadores para consultar el total de incidencias, activos, incidencias abiertas y mantenimientos registrados.

También presenta tablas de consulta para revisar los registros de cada módulo.

## 4.4. Diseño de base de datos

La persistencia utiliza PostgreSQL 17 y Entity Framework Core.

Entre las entidades principales implementadas se encuentran:

| Entidad | Descripción |
|---|---|
| Roles | Roles disponibles para los usuarios |
| Usuarios | Información de los usuarios del sistema |
| Categorias | Clasificación de las incidencias |
| Incidencias | Registro de solicitudes e incidentes |
| HistorialIncidencias | Historial de cambios de las incidencias |
| Activos | Inventario de equipos tecnológicos |
| HistorialActivos | Registro histórico de cambios de activos |
| Mantenimientos | Actividades de mantenimiento de los activos |

Las relaciones permiten asociar incidencias con categorías, solicitantes y técnicos responsables, así como activos con usuarios y mantenimientos.

La estructura se administra mediante migraciones de Entity Framework Core. La base de datos se ejecuta en un contenedor PostgreSQL con volumen persistente.

## 4.5. Tecnologías seleccionadas

| Componente | Tecnología | Uso |
|---|---|---|
| Backend | ASP.NET Core Web API | Servicios REST |
| Lenguaje | C# | Desarrollo de la aplicación |
| Framework | .NET 10 | Plataforma de ejecución |
| Base de datos | PostgreSQL 17 | Persistencia |
| ORM | Entity Framework Core | Acceso a datos y migraciones |
| Frontend | HTML, CSS y JavaScript | Interfaz web |
| Contenedores | Docker | Empaquetado de servicios |
| Orquestación | Kubernetes / Minikube | Ejecución local de contenedores |
| Infraestructura como código | Terraform | Definición de infraestructura |
| Nube prevista | Microsoft Azure | Plataforma cloud objetivo |
| CI/CD | GitHub Actions | Integración continua |
| Monitoreo | Prometheus y Grafana | Métricas y visualización |
| Pruebas | xUnit | Pruebas automatizadas |
| Gestión | Jira | Planificación del trabajo |
| Control de versiones | Git y GitHub | Versionamiento y colaboración |

---

# 5. Implementación de la solución

## 5.1. Preparación del entorno

El desarrollo se realizó en un entorno Windows 11 con Ubuntu mediante WSL2, utilizando Visual Studio Code como entorno de edición.

Se instalaron y configuraron las herramientas necesarias para el desarrollo y ejecución de la plataforma:

- .NET SDK 10.
- Docker y Docker Compose.
- PostgreSQL 17 mediante contenedor.
- Git y GitHub.
- Terraform.
- kubectl y Minikube.
- Prometheus y Grafana mediante Docker Compose.

El proyecto se organizó en una solución .NET denominada ITSM.slnx, con proyectos independientes para dominio, aplicación, infraestructura, API y pruebas.

## 5.2. Implementación del backend

El backend se desarrolló mediante ASP.NET Core Web API y se organizó en capas para separar las responsabilidades del dominio, aplicación, infraestructura y exposición de servicios REST.

Se implementaron endpoints para los módulos de usuarios, categorías, incidencias, activos y mantenimientos.

Entre las operaciones disponibles se encuentran:

| Módulo | Operaciones implementadas |
|---|---|
| Usuarios | Consulta, consulta por identificador y registro |
| Categorías | Consulta y registro |
| Incidencias | Registro, consulta, asignación y actualización de estado |
| Activos | Registro y consulta |
| Mantenimientos | Registro, consulta y actualización |

La API también dispone de un endpoint de salud para verificar su disponibilidad.

Se incorporaron validaciones para evitar registros duplicados y controlar datos incorrectos, devolviendo respuestas HTTP apropiadas según el resultado de cada operación.

## 5.3. Implementación del frontend

Se desarrolló una interfaz web utilizando HTML, CSS y JavaScript.

El panel principal presenta indicadores de incidencias, activos tecnológicos, incidencias abiertas y mantenimientos.

Además, incorpora tablas para visualizar los registros de los módulos principales.

La interfaz se integra con los endpoints de la API para recuperar información desde la base de datos.

Adicionalmente, se publicó una demostración académica independiente mediante GitHub Pages. Esta demostración utiliza datos ficticios y permite visualizar las principales secciones de la plataforma sin conectarse a la base de datos local.

## 5.4. Implementación de la base de datos

Se configuró PostgreSQL 17 como motor de base de datos, ejecutado mediante Docker.

Entity Framework Core se utilizó para gestionar el acceso a datos y las migraciones.

Se implementaron tablas para usuarios, roles, categorías, incidencias, historial de incidencias, activos, historial de activos y mantenimientos.

Se verificó la persistencia de registros mediante las operaciones de la API.

Para conservar los datos ante la recreación de contenedores, se configuró un volumen persistente de Docker.

## 5.5. Implementación de Docker

Se desarrolló un Dockerfile para compilar y publicar la API .NET y generar una imagen de ejecución basada en el entorno ASP.NET Core.

Docker Compose permite ejecutar los siguientes servicios:

| Servicio | Contenedor | Puerto |
|---|---|---|
| API ITSM | itsm-api | 5000 |
| PostgreSQL | itsm-postgres | 5432 |
| Prometheus | itsm-prometheus | 9090 |
| Grafana | itsm-grafana | 3000 |

La configuración permite que los servicios se comuniquen mediante la red interna de Docker Compose.

Se configuró una comprobación de salud para PostgreSQL y se utilizaron volúmenes persistentes para los datos de la base de datos y las herramientas de monitoreo.

Las credenciales de conexión se gestionan mediante variables de entorno y un archivo local `.env`, excluido del repositorio mediante `.gitignore` y del contexto de construcción mediante `.dockerignore`.

## 5.6. Infraestructura como código con Terraform

Se preparó una configuración de Terraform para definir recursos previstos en Microsoft Azure.

La configuración contempla:

- Grupo de recursos.
- Red virtual.
- Subred.
- Azure Container Registry con nivel Basic.
- Cuenta de almacenamiento con redundancia local.

Se ejecutaron los comandos de inicialización, formato y validación de Terraform.

Los resultados confirmaron que la configuración es válida sintácticamente.

No se ejecutó `terraform apply`, por lo que los recursos definidos no fueron aprovisionados en Azure.

## 5.7. Implementación en Microsoft Azure

Microsoft Azure fue seleccionado como plataforma cloud objetivo para la evolución de la solución.

Se revisó la suscripción disponible y se identificó un crédito promocional de USD 200 con fecha de expiración indicada para el 31 de diciembre de 2026.

Debido a las condiciones de actualización de la suscripción a pago por uso y al objetivo de evitar cargos no previstos, se decidió no aceptar dicha actualización ni crear recursos que pudieran generar costos.

Por tanto, la implementación de Azure quedó limitada a la preparación y validación de la infraestructura como código mediante Terraform.

No se afirma que exista una aplicación desplegada en Azure ni que se hayan creado recursos cloud.

## 5.8. Implementación de Kubernetes

Se configuró un entorno local de Kubernetes utilizando Minikube con el controlador Docker.

Se creó un Deployment para ejecutar la API ITSM y un Service para permitir su acceso.

Se configuraron variables de entorno y un Secret de Kubernetes para proporcionar la contraseña de conexión a PostgreSQL sin incluirla directamente en el manifiesto.

La API ejecutada en Kubernetes se conectó con la instancia PostgreSQL disponible en el entorno local.

Se verificó que el pod de la API alcanzara el estado Running y que el Deployment presentara una réplica disponible.

También se validó la respuesta HTTP de un endpoint de mantenimientos mediante el reenvío local de puertos.

La implementación corresponde a un entorno Kubernetes local, no a un clúster AKS en Azure.

## 5.9. Implementación de CI/CD

Se configuró un workflow de GitHub Actions para integración continua.

El flujo se ejecuta ante eventos de push y pull request hacia las ramas configuradas, y también permite ejecución manual.

Las etapas principales son:

1. Descarga del código mediante GitHub Actions.
2. Configuración de .NET 10.
3. Restauración de dependencias.
4. Compilación de la solución en configuración Release.
5. Ejecución de pruebas automatizadas.

Se verificó la ejecución exitosa de los workflows de integración continua.

También se mantuvo un workflow independiente para publicar la documentación y demostración estática mediante GitHub Pages.

La automatización implementada demuestra integración continua y publicación de documentación. No debe confundirse con un despliegue automático de la API en Azure.

## 5.10. Implementación del monitoreo

Se integró Prometheus mediante la biblioteca prometheus-net.AspNetCore en la API.

La aplicación expone métricas HTTP en el endpoint `/metrics`.

Prometheus consulta periódicamente este endpoint para recopilar métricas de la aplicación.

Grafana se configuró como herramienta de visualización y se conectó con Prometheus como fuente de datos.

Se creó un dashboard denominado **ITSM - Monitoreo de Aplicacion**, con paneles para:

- Cantidad de solicitudes HTTP.
- Disponibilidad de la API.
- Latencia de solicitudes HTTP, percentil 95.
- Consumo de memoria del proceso de la API.

Se comprobó que Prometheus identificara la API como objetivo disponible y que las consultas de métricas devolvieran resultados.

El monitoreo implementado corresponde al entorno local de Docker Compose. No se ha configurado monitoreo de infraestructura Azure ni de Kubernetes.

## 5.11. Seguridad

Se incorporaron algunas medidas iniciales de seguridad:

- Hash de contraseñas antes de su almacenamiento.
- Validaciones de entrada en los servicios.
- Gestión de credenciales mediante variables de entorno.
- Uso de Kubernetes Secrets para proporcionar la contraseña de base de datos.
- Exclusión de archivos de configuración sensibles del repositorio y del contexto Docker.

Sin embargo, la aplicación todavía requiere implementar autenticación y autorización completas, además de ampliar las pruebas de seguridad.

Las herramientas Trivy y Checkov forman parte de las herramientas previstas para fortalecer el análisis de seguridad, pero sus resultados no se consideran ejecutados ni validados en esta versión del proyecto.

---

# 6. Pruebas y validación

## 6.1. Estrategia de pruebas

La validación se realizó mediante pruebas de compilación, pruebas automatizadas, pruebas funcionales de API y comprobaciones de infraestructura local.

Se verificó el comportamiento de los módulos principales, la comunicación entre los servicios, la ejecución de contenedores, el despliegue local en Kubernetes y la recopilación de métricas mediante Prometheus.

Las pruebas se ejecutaron en el entorno local de desarrollo y los resultados se recopilaron en el directorio `evidencias/`.

## 6.2. Pruebas unitarias

Se utilizó xUnit como framework de pruebas automatizadas.

Se ejecutó la suite mediante el comando:

`dotnet test ITSM.slnx --configuration Release --no-build`

El resultado obtenido fue:

| Indicador | Resultado |
|---|---:|
| Pruebas totales | 1 |
| Aprobadas | 1 |
| Fallidas | 0 |
| Omitidas | 0 |

La prueba implementada verifica que una nueva entidad de incidencia tenga el estado inicial esperado: Abierto.

El resultado demuestra que la infraestructura básica de pruebas está operativa. Se recomienda ampliar la suite para cubrir servicios, validaciones, repositorios y transiciones de estado.

## 6.3. Verificaciones manuales de integración

Se realizaron verificaciones manuales para comprobar la comunicación entre los componentes principales de la solución.

Se verificó la comunicación entre la API y PostgreSQL mediante operaciones de consulta y registro, comprobando que los datos se almacenaran y recuperaran correctamente.

La base de datos se ejecutó en un contenedor independiente y la API se conectó utilizando la configuración definida para el entorno local.

También se comprobó la integración de Prometheus con la API mediante la exposición del endpoint de métricas y la consulta de métricas HTTP.

Estas verificaciones permitieron validar la interacción entre los componentes. No se implementó una suite automatizada específica de pruebas de integración.

## 6.4. Pruebas funcionales

Se realizaron operaciones de validación sobre los módulos principales.

| Módulo | Validación realizada | Resultado |
|---|---|---|
| Usuarios | Consulta y registro | Correcto |
| Usuarios | Correo duplicado | HTTP 409 |
| Usuarios | Contraseña corta o rol inválido | HTTP 400 |
| Categorías | Consulta y registro | Correcto |
| Categorías | Nombre duplicado | HTTP 409 |
| Incidencias | Registro y consulta | Correcto |
| Incidencias | Asignación de técnico | Correcto |
| Incidencias | Cambio de estado y persistencia del historial | Correcto |
| Activos | Registro y consulta | Correcto |
| Activos | Código duplicado | HTTP 409 |
| Mantenimientos | Registro, consulta y actualización | Correcto |

Las validaciones se realizaron utilizando los endpoints de la API y registros académicos de prueba.

## 6.5. Pruebas de API

Se comprobó el funcionamiento de los endpoints principales y el comportamiento de las respuestas HTTP.

Entre los resultados observados se encuentran:

- HTTP 200 para consultas exitosas.
- HTTP 201 para registros creados correctamente.
- HTTP 400 para datos de entrada inválidos.
- HTTP 404 para recursos inexistentes.
- HTTP 409 para conflictos, como registros duplicados.

También se verificó la disponibilidad del endpoint de salud de la aplicación.

## 6.6. Pruebas de contenedores y Kubernetes

Se comprobó que Docker Compose ejecutara los cuatro servicios principales:

- API ITSM.
- PostgreSQL.
- Prometheus.
- Grafana.

PostgreSQL presentó estado saludable y los servicios restantes se mantuvieron activos.

En Minikube se verificó la disponibilidad de los componentes del clúster, el estado Running del pod de la API y la disponibilidad de la réplica del Deployment.

Se ejecutó una solicitud HTTP al endpoint de mantenimientos a través del reenvío de puertos, obteniendo una respuesta satisfactoria.

Las evidencias se encuentran en `evidencias/kubernetes/` y `evidencias/monitoring/`.

## 6.7. Validación de Terraform

Se ejecutaron los siguientes comandos:

- `terraform init`
- `terraform fmt`
- `terraform validate`

La inicialización y validación finalizaron correctamente.

La configuración fue revisada sintácticamente, pero no se ejecutó un plan de aprovisionamiento ni se aplicaron cambios en Azure.

Por tanto, el resultado demuestra la validez de la configuración Terraform, no la creación de infraestructura cloud.

## 6.8. Análisis de seguridad

Se aplicaron controles iniciales para proteger credenciales y validar entradas de la aplicación.

Se configuró la exclusión de archivos sensibles del repositorio y del contexto de construcción Docker, y se utilizó un Secret de Kubernetes para suministrar la contraseña de base de datos.

No se dispone todavía de un informe de análisis con Trivy o Checkov. Estas herramientas quedan identificadas como actividades de mejora y no se presentan resultados de escaneo inexistentes.

## 6.9. Resultados consolidados

| Área | Resultado | Estado |
|---|---|---|
| Compilación .NET | Cinco proyectos compilados correctamente | Aprobado |
| Pruebas xUnit | 1 aprobada, 0 fallidas | Aprobado |
| API y PostgreSQL | Operaciones funcionales verificadas | Aprobado |
| Docker Compose | Cuatro servicios activos | Aprobado |
| Kubernetes local | API ejecutándose en Minikube | Aprobado |
| GitHub Actions CI | Workflows ejecutados correctamente | Aprobado |
| GitHub Pages | Publicación de demostración estática | Aprobado |
| Prometheus | API identificada como objetivo disponible | Aprobado |
| Grafana | Dashboard con cuatro paneles | Aprobado |
| Terraform | Inicialización, formato y validación | Aprobado |
| Azure | Sin recursos aprovisionados | Pendiente |
| Trivy y Checkov | Sin informes de escaneo | Pendiente |
| Autenticación completa | No implementada | Pendiente |

Los resultados se respaldan con los archivos disponibles en el directorio `evidencias/`, así como con el historial de ejecuciones del repositorio GitHub.

---

# 7. Resultados e insights

## 7.1. Resultados funcionales

Se implementó una plataforma ITSM que permite centralizar el registro y consulta de incidencias, activos tecnológicos y mantenimientos.

La aplicación cuenta con un panel principal que presenta indicadores y tablas de consulta para facilitar la revisión de la información.

Se verificó el registro de datos de prueba y la persistencia de las operaciones en PostgreSQL.

Entre los resultados funcionales obtenidos se encuentran:

- Registro y consulta de usuarios y categorías.
- Registro y seguimiento de incidencias.
- Asignación de técnicos y actualización de estados.
- Conservación del historial de incidencias.
- Registro y consulta de activos tecnológicos.
- Registro y actualización de mantenimientos.
- Visualización de indicadores en el panel principal.

## 7.2. Resultados de infraestructura

Se logró ejecutar la solución mediante Docker Compose, integrando API, PostgreSQL, Prometheus y Grafana.

Adicionalmente, se configuró un entorno local de Kubernetes mediante Minikube, donde se desplegó la API y se verificó su disponibilidad.

Se elaboró una configuración de Terraform para definir recursos previstos en Azure y se validó su estructura.

No se realizó aprovisionamiento de infraestructura en Azure. La solución se encuentra validada en entornos locales y preparada documentalmente para una futura evolución hacia la nube.

## 7.3. Resultados de CI/CD

Se implementó un workflow de integración continua en GitHub Actions que automatiza la restauración de dependencias, compilación y ejecución de pruebas.

Las ejecuciones verificadas finalizaron correctamente.

También se configuró la publicación automática de la demostración estática mediante GitHub Pages.

El repositorio público permite consultar el código fuente, la documentación y los resultados de las ejecuciones.

## 7.4. Resultados de monitoreo

Se integró Prometheus con la API para recopilar métricas HTTP.

Grafana se conectó con Prometheus y se configuró un dashboard con cuatro paneles:

1. Solicitudes HTTP.
2. Disponibilidad de la API.
3. Latencia de la API, percentil 95.
4. Consumo de memoria del proceso.

Las consultas a Prometheus devolvieron resultados y el objetivo de monitoreo de la API se encontró disponible durante las verificaciones realizadas.

## 7.5. Resultados de seguridad

Se incorporaron medidas iniciales de protección de credenciales, hash de contraseñas y validación de entradas.

Se utilizaron variables de entorno y Kubernetes Secrets para evitar incluir directamente la contraseña de base de datos en los archivos de configuración versionados.

Sin embargo, todavía es necesario implementar autenticación y autorización completas, realizar análisis automatizados con herramientas especializadas y ampliar las pruebas de seguridad.

## 7.6. Dificultades encontradas y soluciones

Durante el desarrollo se identificaron dificultades técnicas que requirieron acciones correctivas.

| Dificultad | Acción realizada | Resultado |
|---|---|---|
| Integración de proyectos .NET | Organización de referencias entre capas | Solución compilada |
| Configuración de PostgreSQL | Uso de Docker Compose y migraciones EF Core | Persistencia operativa |
| Integración con GitHub | Resolución de conflictos del workflow | Repositorio sincronizado |
| Ejecución de Kubernetes | Configuración de Deployment, Service y Secret | API disponible en Minikube |
| Integración de Prometheus | Exposición del endpoint `/metrics` | Métricas recopiladas |
| Conexión de Grafana | Configuración de fuente Prometheus | Dashboard operativo |
| Restricciones de Azure | Decisión de no activar pago por uso | Se evitó asumir costos no previstos |

## 7.7. Aprendizajes obtenidos

El desarrollo permitió aplicar conocimientos de arquitectura de software, desarrollo de API REST, persistencia relacional, contenerización, orquestación, infraestructura como código, integración continua y monitoreo.

También permitió comprender la importancia de validar cada componente por separado y conservar evidencias verificables durante el ciclo de desarrollo.

Se reforzaron conocimientos sobre integración entre herramientas, diagnóstico de errores, administración de entornos Linux y control de versiones mediante Git.

---

# 8. Conclusiones y recomendaciones

## 8.1. Conclusiones

El proyecto permitió diseñar e implementar un prototipo funcional de una plataforma de gestión de servicios TI y activos tecnológicos.

Se cumplió el objetivo principal de desarrollar una solución que centraliza las operaciones básicas de Help Desk, inventario tecnológico y mantenimiento, utilizando una arquitectura basada en ASP.NET Core Web API y PostgreSQL.

Desde el enfoque DevOps, se logró contenerizar la aplicación, ejecutarla en un entorno local de Kubernetes, automatizar la integración continua mediante GitHub Actions e incorporar monitoreo técnico con Prometheus y Grafana.

La validación de Terraform permitió preparar una base de infraestructura como código orientada a Microsoft Azure. Sin embargo, no se realizó un despliegue cloud debido a las condiciones de la suscripción y a la decisión de evitar cargos no previstos.

Los resultados demuestran la integración de distintas herramientas del ciclo de vida DevOps y la capacidad de construir, ejecutar y supervisar una aplicación en un entorno local controlado.

El proyecto constituye una base técnica para futuras ampliaciones y para una eventual implementación en infraestructura cloud.

## 8.2. Recomendaciones

Se recomienda continuar la evolución de la plataforma mediante las siguientes acciones:

- Implementar autenticación segura y autorización basada en roles.
- Ampliar las pruebas unitarias y de integración.
- Incorporar análisis de vulnerabilidades con Trivy y Checkov.
- Mejorar la validación de entradas y el manejo de errores.
- Implementar respaldos automáticos de PostgreSQL.
- Incorporar mecanismos de notificación de incidencias.
- Ampliar los indicadores de gestión y los reportes.
- Configurar monitoreo de infraestructura y alertas.
- Revisar los costos y requisitos de Azure antes de cualquier aprovisionamiento.

## 8.3. Trabajo futuro

Como evolución del proyecto se propone:

1. Implementar autenticación mediante JWT y autorización por roles.
2. Incorporar notificaciones automáticas por correo electrónico.
3. Añadir acuerdos de nivel de servicio (SLA) y medición de tiempos de atención.
4. Implementar reportes de incidencias por prioridad, categoría y técnico.
5. Incorporar análisis de seguridad automatizado al pipeline.
6. Mejorar la estrategia de pruebas automatizadas.
7. Implementar respaldos y recuperación de datos.
8. Evaluar un despliegue cloud económico en Microsoft Azure, sujeto a la disponibilidad de créditos y condiciones de facturación.
9. Evaluar AKS únicamente cuando exista presupuesto y justificación operativa.

---

# 9. Referencias bibliográficas

Las siguientes fuentes corresponden a la documentación oficial de las tecnologías utilizadas y consideradas durante el desarrollo del proyecto.

1. Microsoft. (s. f.). *Documentación de ASP.NET Core*. Microsoft Learn. https://learn.microsoft.com/aspnet/core/

2. Microsoft. (s. f.). *.NET documentation*. Microsoft Learn. https://learn.microsoft.com/dotnet/

3. PostgreSQL Global Development Group. (s. f.). *PostgreSQL Documentation*. https://www.postgresql.org/docs/

4. Docker Inc. (s. f.). *Docker Documentation*. https://docs.docker.com/

5. Kubernetes Authors. (s. f.). *Kubernetes Documentation*. https://kubernetes.io/docs/

6. HashiCorp. (s. f.). *Terraform Documentation*. https://developer.hashicorp.com/terraform/docs

7. Microsoft. (s. f.). *Azure Documentation*. Microsoft Learn. https://learn.microsoft.com/azure/

8. GitHub. (s. f.). *GitHub Actions Documentation*. https://docs.github.com/actions

9. Prometheus Authors. (s. f.). *Prometheus Documentation*. https://prometheus.io/docs/

10. Grafana Labs. (s. f.). *Grafana Documentation*. https://grafana.com/docs/

11. xUnit.net. (s. f.). *xUnit Documentation*. https://xunit.net/

12. Entity Framework Core. (s. f.). *Entity Framework Core Documentation*. Microsoft Learn. https://learn.microsoft.com/ef/core/

# 10. Anexos

Los anexos contienen información técnica y evidencias que respaldan las actividades realizadas durante el desarrollo del proyecto.

## Anexo A. Documentación de planificación

Se incluyen los documentos de definición del proyecto, backlog, diseño funcional, diseño de base de datos, diseño técnico, planificación DevOps, pruebas y estructura del informe.

Ubicación: `docs/`

## Anexo B. Arquitectura y diseño

Se incluyen los documentos técnicos que describen la arquitectura modular, los componentes de la aplicación, las entidades principales y las decisiones tecnológicas.

Ubicación: `docs/03-diseno-funcional.md`, `docs/04-diseno-base-datos.md` y `docs/05-diseno-tecnico.md`.

## Anexo C. Infraestructura como código

Se incluyen los archivos Terraform y las evidencias de inicialización, formato y validación.

Ubicación: `terraform/` y `evidencias/terraform/`.

La infraestructura se encuentra definida y validada, pero no fue aprovisionada en Azure.

## Anexo D. Contenerización

Se incluyen el Dockerfile, Docker Compose y los archivos de configuración necesarios para ejecutar la aplicación y sus servicios asociados.

Ubicación: raíz del repositorio.

## Anexo E. Kubernetes

Se incluyen los manifiestos de Kubernetes y las evidencias de nodos, pods, deployments, servicios y validación de la API.

Ubicación: `k8s/` y `evidencias/kubernetes/`.

## Anexo F. Integración continua

Se incluyen los workflows de GitHub Actions y las evidencias de compilación y pruebas automatizadas.

Ubicación: `.github/workflows/` y `evidencias/ci/`.

## Anexo G. Monitoreo

Se incluye la configuración de Prometheus, la documentación del monitoreo y la captura del dashboard de Grafana.

Ubicación: `monitoring/`, `docs/10-monitoreo-prometheus-grafana.md`, `evidencias/monitoring/` y `evidencias/azure/03-dashboard-registros-anterior.png` (captura del dashboard).

## Anexo H. Pruebas de aplicación

Se incluyen los resultados de consulta de incidencias, activos y mantenimientos.

Ubicación: `evidencias/aplicacion/`.

## Anexo I. Repositorio y demostración

Repositorio de código fuente:

https://github.com/Felipe2393/clase_devops

Demostración web:

https://felipe2393.github.io/clase_devops/

Demostración funcional estática:

https://felipe2393.github.io/clase_devops/demo.html

La demostración estática utiliza datos académicos ficticios y no representa una conexión con la base de datos local.

## Anexo J. Consideraciones sobre el despliegue cloud

La configuración de Terraform representa la infraestructura objetivo para una futura implementación en Microsoft Azure.

No se incluye evidencia de despliegue en Azure porque no se aprovisionaron recursos cloud durante el desarrollo.

La ejecución de la aplicación y las pruebas de orquestación se realizaron en entornos locales mediante Docker Compose y Minikube.

---

# Fin del informe