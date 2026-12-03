# Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure

## 1. Identificación del proyecto

| Campo | Descripción |
|---|---|
| **Nombre del proyecto** | Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure |
| **Nombre corto** | ITSM & Asset Management DevOps |
| **Tipo de proyecto** | Proyecto de desarrollo de software e implementación de prácticas DevOps |
| **Modalidad** | Individual |
| **Área de aplicación** | Tecnologías de la Información (TI) |
| **Enfoque tecnológico** | Cloud Computing, DevOps, automatización, contenedores, infraestructura como código y monitoreo |
| **Plataforma cloud** | Microsoft Azure |
| **Responsable** | Desarrollador del proyecto |
| **Estado inicial** | En planificación |

## 2. Descripción general

El proyecto consiste en diseñar y desarrollar una plataforma web orientada a la gestión de servicios de Tecnologías de la Información (TI) y activos tecnológicos.

La solución permitirá centralizar el registro, seguimiento y atención de incidencias y solicitudes de soporte técnico, así como administrar el inventario de equipos tecnológicos y mantener un historial de sus asignaciones y mantenimientos.

Adicionalmente, el proyecto incorporará prácticas y herramientas DevOps para automatizar el ciclo de vida de la aplicación, desde el control de versiones y las pruebas hasta la construcción de contenedores, el aprovisionamiento de infraestructura y el despliegue en la nube.

La propuesta contempla el uso de Microsoft Azure como plataforma cloud, Terraform para infraestructura como código, Docker y Kubernetes para la contenedorización y orquestación, GitHub Actions para CI/CD y Prometheus con Grafana para el monitoreo de la infraestructura y los servicios.

El desarrollo se realizará de manera individual y progresiva, documentando las actividades, configuraciones, pruebas y evidencias obtenidas durante cada etapa.

## 3. Planteamiento del problema

### 3.1. Situación actual

En muchas organizaciones, el área de Tecnologías de la Información (TI) recibe solicitudes de soporte técnico, reportes de incidencias y requerimientos mediante diferentes canales de comunicación, como llamadas telefónicas, correos electrónicos y aplicaciones de mensajería instantánea.

Esta situación dificulta la centralización de la información y el seguimiento ordenado de las solicitudes, especialmente cuando no se dispone de una herramienta especializada de mesa de ayuda o sistema de gestión de tickets.

En el contexto que motiva este proyecto, se identifica la necesidad de mejorar la organización y trazabilidad de las actividades de soporte TI, así como disponer de un mecanismo centralizado para administrar los activos tecnológicos.

Entre las principales limitaciones identificadas se encuentran:

- **Ausencia de una mesa de ayuda centralizada:** las solicitudes se reciben mediante diferentes canales, sin un registro único y estructurado.
- **Falta de trazabilidad:** resulta difícil consultar el estado, responsable, prioridad e historial de atención de cada solicitud.
- **Gestión limitada de activos tecnológicos:** no se dispone de una plataforma integrada que permita consultar de manera centralizada las características, asignaciones, estados y mantenimientos de los equipos.
- **Historial de incidencias disperso:** no existe una relación sistematizada entre los problemas reportados y los activos tecnológicos afectados.
- **Ausencia de indicadores consolidados:** se dificulta obtener estadísticas sobre volumen de incidencias, tiempos de resolución, solicitudes pendientes y problemas recurrentes.

### 3.2. Problema principal

La falta de una plataforma centralizada para gestionar los servicios de soporte técnico y los activos tecnológicos dificulta el registro, seguimiento, control y análisis de las actividades del área de Tecnologías de la Información.

### 3.3. Consecuencias identificadas

Esta problemática puede generar las siguientes consecuencias:

- Pérdida o duplicidad de información relacionada con las solicitudes de soporte.
- Dificultad para priorizar y asignar adecuadamente las incidencias.
- Falta de visibilidad sobre las solicitudes pendientes y su estado de atención.
- Limitaciones para conocer el historial técnico de los equipos.
- Dificultad para identificar problemas recurrentes.
- Menor disponibilidad de información para la toma de decisiones y la planificación del mantenimiento tecnológico.

### 3.4. Necesidad de solución

Ante esta situación, se propone desarrollar una plataforma web que integre las funcionalidades de Help Desk, mesa de ayuda y gestión de activos tecnológicos.

La solución permitirá centralizar las solicitudes, organizar su atención, mantener un inventario actualizado y generar indicadores que faciliten el seguimiento y análisis de los servicios TI.

Asimismo, se implementarán prácticas DevOps para automatizar y estandarizar el proceso de desarrollo, pruebas, construcción, despliegue y monitoreo de la aplicación.

## 4. Objetivos del proyecto

### 4.1. Objetivo general

Diseñar y desarrollar una plataforma web para la gestión integral de servicios de Tecnologías de la Información y activos tecnológicos, aplicando prácticas y herramientas DevOps que permitan automatizar el ciclo de vida del software, gestionar la infraestructura mediante código, implementar procesos de integración y entrega continua, y monitorear el funcionamiento de la solución en un entorno cloud basado en Microsoft Azure.

### 4.2. Objetivos específicos

1. **Implementar una plataforma de Help Desk:** desarrollar funcionalidades para registrar, clasificar, priorizar, asignar y realizar seguimiento de incidencias y solicitudes de soporte técnico.

2. **Desarrollar un módulo de gestión de activos tecnológicos:** permitir el registro, consulta, actualización y seguimiento de equipos informáticos, asignaciones, estados y mantenimientos.

3. **Implementar indicadores y reportes:** proporcionar información sobre incidencias, prioridades, estados, tiempos de resolución, desempeño de atención y situación del inventario tecnológico.

4. **Aplicar contenedorización:** empaquetar la aplicación y sus componentes mediante Docker, facilitando su ejecución y despliegue en diferentes entornos.

5. **Automatizar la infraestructura:** utilizar Terraform como herramienta de infraestructura como código (IaC), definiendo recursos cloud mediante configuraciones versionadas, reutilizables y parametrizadas.

6. **Implementar integración y entrega continua (CI/CD):** configurar flujos de trabajo con GitHub Actions para automatizar la compilación, ejecución de pruebas, validaciones y despliegues de la aplicación.

7. **Implementar orquestación de contenedores:** preparar el despliegue de la solución utilizando Kubernetes y los servicios correspondientes de Microsoft Azure.

8. **Implementar monitoreo y observabilidad:** integrar Prometheus y Grafana para supervisar la disponibilidad, consumo de recursos y estado de los componentes de la plataforma.

9. **Incorporar controles de seguridad:** utilizar herramientas como Trivy y Checkov para analizar vulnerabilidades en imágenes de contenedores y configuraciones de infraestructura como código.

10. **Documentar y validar la solución:** registrar las configuraciones, procedimientos, pruebas y evidencias obtenidas durante el desarrollo, automatización y despliegue del proyecto.

## 5. Alcance del proyecto

### 5.1. Alcance funcional

La plataforma estará compuesta por tres módulos principales orientados a centralizar la gestión de los servicios de Tecnologías de la Información y los activos tecnológicos.

#### 5.1.1. Módulo de Help Desk y Mesa de Ayuda

Permitirá centralizar el registro, clasificación, asignación y seguimiento de incidencias y solicitudes de servicios TI.

Funcionalidades previstas:

- Registrar incidencias y solicitudes de soporte técnico.
- Clasificar las solicitudes mediante categorías.
- Establecer niveles de prioridad según la importancia y urgencia.
- Asignar solicitudes a técnicos responsables.
- Gestionar los estados de las solicitudes: abierto, asignado, en proceso, resuelto y cerrado.
- Registrar comentarios y observaciones durante la atención.
- Mantener un historial de cambios y actividades de cada solicitud.
- Consultar solicitudes pendientes, vencidas y atendidas.
- Registrar fechas de creación, asignación, atención y resolución.
- Consultar el detalle de las incidencias y su responsable.

#### 5.1.2. Módulo de Gestión de Activos Tecnológicos

Permitirá administrar y mantener un inventario centralizado de los recursos tecnológicos de la organización.

Funcionalidades previstas:

- Registrar equipos informáticos y tecnológicos, como computadoras, laptops, impresoras y servidores.
- Gestionar códigos de inventario y números de serie.
- Registrar marca, modelo y características técnicas de los equipos.
- Asociar los activos con usuarios, áreas responsables y ubicaciones.
- Gestionar los estados de los activos: disponible, asignado, en mantenimiento y dado de baja.
- Registrar mantenimientos preventivos y correctivos.
- Consultar el historial de mantenimiento de cada activo.
- Registrar observaciones relacionadas con el estado y funcionamiento de los equipos.
- Relacionar incidencias y solicitudes con los activos tecnológicos afectados.

#### 5.1.3. Módulo de Indicadores y Reportes

Permitirá consultar información consolidada para analizar el comportamiento de las solicitudes de soporte y la situación de los activos tecnológicos.

Indicadores previstos:

- Total de incidencias y solicitudes registradas.
- Cantidad de incidencias por estado.
- Cantidad de incidencias por nivel de prioridad.
- Incidencias asignadas por técnico responsable.
- Tiempo promedio de resolución de incidencias.
- Porcentaje de incidencias resueltas.
- Cantidad de activos tecnológicos por estado.
- Mantenimientos pendientes y realizados.
- Problemas recurrentes por equipo y categoría.
- Historial de solicitudes y actividades de soporte.

Los indicadores de este módulo estarán orientados a la gestión del servicio de TI y la toma de decisiones.

Se diferenciarán de los tableros de monitoreo técnico implementados con Prometheus y Grafana, que estarán orientados a supervisar la infraestructura y el funcionamiento de la plataforma, incluyendo consumo de CPU, memoria, disponibilidad y estado de los contenedores.

### 5.2. Alcance tecnológico y DevOps

El proyecto contempla el desarrollo de una aplicación web y la implementación progresiva de prácticas DevOps mediante las siguientes tecnologías y herramientas:

**Desarrollo de software:**

- ASP.NET Core Web API con C# y .NET 10 LTS para el desarrollo del backend.
- PostgreSQL como sistema de gestión de base de datos.
- Entity Framework Core para el acceso y administración de datos.
- HTML, CSS, Bootstrap y JavaScript para el desarrollo de la interfaz web.
- Arquitectura modular monolítica para organizar los componentes funcionales de la aplicación.

**Contenedorización:**

- Docker para construir imágenes de la aplicación.
- Docker Compose para configurar y ejecutar los servicios durante el desarrollo y las pruebas locales.
- Definición de configuraciones y variables de entorno para parametrizar la ejecución de los componentes.

**Infraestructura como código (IaC):**

- Terraform para definir y administrar la infraestructura mediante código.
- Organización modular y parametrizada de las configuraciones.
- Preparación de ambientes independientes para desarrollo, pruebas y producción.
- Versionamiento de los archivos de infraestructura mediante Git y GitHub.

**Plataforma cloud y orquestación:**

- Microsoft Azure como plataforma de infraestructura en la nube.
- Azure Container Registry (ACR) para almacenar las imágenes de contenedores.
- Azure Kubernetes Service (AKS) para la orquestación y administración de contenedores.
- Azure Storage y los recursos de red necesarios según el diseño de infraestructura.
- Kubernetes para definir los despliegues, servicios y configuraciones de la aplicación.

**Integración y entrega continua (CI/CD):**

- Git y GitHub para el control de versiones del código fuente.
- GitHub Actions para automatizar los procesos de integración y entrega continua.
- Automatización de compilaciones, ejecución de pruebas y validaciones.
- Construcción y publicación de imágenes de contenedores.
- Configuración de flujos de despliegue diferenciados por ambiente.

**Monitoreo y observabilidad:**

- Prometheus para recopilar métricas de los componentes supervisados.
- Grafana para visualizar métricas mediante tableros de monitoreo.
- Supervisión de disponibilidad, consumo de recursos, CPU, memoria y estado de los componentes desplegados.

**Seguridad y calidad:**

- Trivy para analizar vulnerabilidades en imágenes de contenedores y componentes compatibles.
- Checkov para validar configuraciones de infraestructura como código.
- Aplicación de buenas prácticas para el manejo de variables de entorno, credenciales y secretos.
- Incorporación de pruebas y validaciones automatizadas dentro del proceso CI/CD.

**Gestión del proyecto:**

- Jira para organizar el backlog, historias de usuario, tareas y seguimiento del avance.
- GitHub para administrar el repositorio y el historial de cambios.
- Documentación técnica de las actividades y configuraciones realizadas.

### 5.3. Entregables previstos

Como resultado del proyecto se espera obtener los siguientes entregables:

1. **Aplicación web funcional:** plataforma para la gestión de incidencias, solicitudes de soporte y activos tecnológicos.
2. **Código fuente:** repositorio GitHub con el código de la aplicación y su historial de versiones.
3. **Base de datos:** estructura de PostgreSQL, entidades, relaciones y configuraciones necesarias para almacenar la información.
4. **Contenedorización:** Dockerfile y archivos Docker Compose para construir y ejecutar los componentes de la solución.
5. **Infraestructura como código:** archivos y módulos Terraform para definir los recursos de infraestructura.
6. **Gestión de ambientes:** configuraciones parametrizadas para los ambientes de desarrollo, pruebas y producción.
7. **Automatización CI/CD:** workflows de GitHub Actions para compilación, pruebas, validaciones y despliegues.
8. **Orquestación:** manifiestos y configuraciones Kubernetes para desplegar y administrar los componentes de la aplicación.
9. **Monitoreo:** configuración de Prometheus y tableros Grafana para supervisar el funcionamiento técnico de la solución.
10. **Seguridad:** configuraciones y evidencias de análisis realizados con Trivy y Checkov.
11. **Gestión del proyecto:** backlog, historias de usuario y seguimiento de actividades en Jira.
12. **Documentación y evidencias:** informe técnico, diagramas, procedimientos, resultados de pruebas y evidencias de ejecución del proyecto.

### 5.4. Limitaciones y exclusiones

Para mantener el proyecto dentro de un alcance técnicamente viable y realizable, se establecen las siguientes limitaciones:

- La solución será desarrollada como un prototipo funcional con fines académicos y demostrativos.
- El proyecto no contempla la instalación directa de la plataforma en los sistemas productivos de una empresa.
- Se utilizarán datos ficticios para las pruebas y demostraciones.
- No se incorporará información confidencial de organizaciones, trabajadores, usuarios o infraestructura real.
- La implementación de recursos en Microsoft Azure estará condicionada a la disponibilidad de créditos promocionales y a la evaluación previa de los costos.
- Se priorizará el desarrollo y las pruebas locales antes de realizar despliegues en la nube.
- Los ambientes de desarrollo, pruebas y producción se prepararán mediante configuraciones independientes; se documentará su despliegue efectivo únicamente cuando haya sido ejecutado y verificado.
- No se contempla inicialmente una arquitectura de microservicios; se utilizará una arquitectura modular monolítica para mantener una complejidad controlada.
- No se contempla el desarrollo de aplicaciones móviles nativas para Android o iOS.
- No se contempla la integración con sistemas corporativos reales ni con directorios empresariales de producción.
- Las funcionalidades se limitarán a los módulos establecidos en el alcance funcional, pudiendo incorporarse ajustes menores durante el desarrollo sin comprometer los objetivos principales.

### 5.5. Criterios generales de aceptación

El proyecto se considerará satisfactorio cuando se cumplan y se puedan demostrar los siguientes criterios:

**Funcionalidad de la aplicación:**

- Se puedan registrar, consultar y gestionar incidencias y solicitudes de soporte.
- Se puedan clasificar las solicitudes por categoría y prioridad.
- Se puedan asignar solicitudes a técnicos y actualizar sus estados.
- Se pueda consultar el historial de atención de cada solicitud.
- Se puedan registrar, actualizar y consultar activos tecnológicos.
- Se pueda consultar el historial de asignaciones y mantenimientos de los activos.
- Los indicadores y reportes presenten información coherente con los datos registrados.

**Contenedorización e infraestructura:**

- La aplicación pueda construirse y ejecutarse mediante Docker.
- Los servicios necesarios puedan configurarse mediante Docker Compose.
- Existan configuraciones Terraform organizadas, versionadas y parametrizadas.
- Se encuentren definidos los recursos y configuraciones correspondientes a los ambientes previstos.

**Integración y entrega continua:**

- Existan workflows de GitHub Actions para automatizar la compilación y ejecución de pruebas.
- Se realicen validaciones de calidad y seguridad dentro del proceso automatizado.
- Los procesos de publicación y despliegue estén configurados y cuenten con evidencias verificables de ejecución.

**Orquestación y monitoreo:**

- Existan configuraciones Kubernetes para desplegar los componentes de la aplicación.
- Se disponga de mecanismos para supervisar la disponibilidad y el estado de los componentes.
- Prometheus y Grafana permitan visualizar las métricas técnicas que hayan sido configuradas.

**Seguridad y documentación:**

- Se hayan incorporado herramientas de análisis de seguridad para contenedores e infraestructura como código.
- Se documenten las configuraciones, pruebas, dificultades y soluciones encontradas.
- Se presenten evidencias verificables que permitan demostrar los resultados alcanzados.

El cumplimiento de estos criterios se registrará de acuerdo con las actividades realmente ejecutadas. No se considerará implementada una funcionalidad, infraestructura o automatización únicamente por tener su configuración propuesta o documentada.


## 6. Justificación del proyecto

### 6.1. Justificación operativa

La gestión de los servicios de TI requiere mecanismos que permitan registrar, organizar y realizar seguimiento a las incidencias, solicitudes de soporte y activos tecnológicos.

Cuando estas actividades se gestionan mediante diferentes canales de comunicación y registros independientes, resulta más difícil mantener una trazabilidad adecuada, conocer el estado de las solicitudes, identificar problemas recurrentes y disponer de información confiable para la toma de decisiones.

Por ello, se propone desarrollar una plataforma centralizada que integre las funcionalidades de Help Desk, Mesa de Ayuda y Gestión de Activos Tecnológicos, permitiendo organizar la atención de los usuarios y mantener un historial de las actividades realizadas.

### 6.2. Justificación tecnológica

El desarrollo de una solución propia permitirá aplicar tecnologías actuales para construir una plataforma web modular, escalable y mantenible.

La utilización de ASP.NET Core, C#, PostgreSQL y Entity Framework Core permitirá implementar la lógica de negocio y la persistencia de información. Asimismo, Docker y Kubernetes facilitarán la contenerización y orquestación de los componentes de la aplicación.

La incorporación de Terraform permitirá definir y administrar la infraestructura mediante código, mientras que GitHub Actions permitirá automatizar procesos de integración, pruebas y despliegue continuo.

Finalmente, Prometheus y Grafana permitirán supervisar el comportamiento técnico de la plataforma y visualizar métricas relacionadas con la disponibilidad y el consumo de recursos.

### 6.3. Justificación académica y profesional

El proyecto permitirá integrar los conocimientos adquiridos durante la formación en DevOps mediante el desarrollo de una solución que aborda una necesidad real de gestión de servicios de TI.

Además de construir una aplicación funcional, se busca demostrar la aplicación práctica de control de versiones, automatización, infraestructura como código, contenedores, orquestación, monitoreo y prácticas básicas de seguridad.

La experiencia obtenida permitirá fortalecer competencias relacionadas con DevOps, administración de infraestructura, servicios en la nube y automatización de procesos, contribuyendo al desarrollo profesional en estas áreas.

### 6.4. Beneficios esperados

Con la implementación progresiva de la solución se esperan los siguientes beneficios:

- Centralizar el registro y seguimiento de incidencias y solicitudes de soporte.
- Mejorar la trazabilidad de la atención mediante estados, responsables e historiales.
- Mantener un inventario organizado de los activos tecnológicos.
- Facilitar la identificación de mantenimientos pendientes y problemas recurrentes.
- Obtener indicadores que apoyen la gestión y toma de decisiones del área de TI.
- Automatizar procesos de compilación, pruebas y despliegue mediante CI/CD.
- Gestionar infraestructura mediante código y aplicar prácticas de monitoreo y seguridad.
- Contar con una solución documentada y reproducible para demostrar los conocimientos adquiridos.

Los beneficios descritos representan resultados esperados del proyecto y deberán evaluarse mediante las funcionalidades y pruebas que se implementen efectivamente.


## 7. Arquitectura general de la solución

### 7.1. Tipo de arquitectura

La solución utilizará una arquitectura de monolito modular, implementada mediante ASP.NET Core Web API con C# y .NET 10 LTS.

La aplicación estará organizada en módulos funcionales independientes a nivel lógico, pero integrados dentro de un mismo backend. Este enfoque permitirá mantener una estructura ordenada, facilitar el mantenimiento y evitar la complejidad adicional de implementar microservicios para el alcance del proyecto.

La arquitectura estará preparada para ejecutarse mediante contenedores Docker y, posteriormente, desplegarse en Kubernetes.

### 7.2. Componentes principales

La arquitectura estará conformada por los siguientes componentes:

**1. Capa de presentación:**

- Interfaz web desarrollada con HTML, CSS, Bootstrap y JavaScript.
- Acceso de los usuarios mediante un navegador web.
- Consumo de los servicios expuestos por el backend mediante API REST.

**2. Capa de aplicación y lógica de negocio:**

- ASP.NET Core Web API con C# y .NET 10 LTS.
- Módulo de Help Desk y Mesa de Ayuda.
- Módulo de Gestión de Activos Tecnológicos.
- Módulo de reportes e indicadores de gestión.
- Entity Framework Core para el acceso a los datos.

**3. Capa de datos:**

- PostgreSQL como motor de base de datos.
- Almacenamiento de usuarios, incidencias, solicitudes, activos e historiales.
- Configuración de conexión mediante variables de entorno y mecanismos seguros para administrar credenciales.

**4. Capa de contenedores y orquestación:**

- Docker para construir las imágenes de la aplicación.
- Docker Compose para ejecutar y probar los componentes durante el desarrollo local.
- Kubernetes para la orquestación de los contenedores.
- Azure Kubernetes Service (AKS) como plataforma de orquestación en la nube, sujeto a la disponibilidad de créditos y a la evaluación de costos.

**5. Capa de infraestructura como código:**

- Terraform para definir y administrar los recursos de infraestructura.
- Azure Container Registry (ACR) para almacenar las imágenes de contenedores.
- Azure Virtual Network (VNet) para la infraestructura de red.
- Azure Storage para los recursos de almacenamiento que requiera la solución.
- Configuración parametrizada para los ambientes de desarrollo, pruebas y producción.

**6. Capa de integración y entrega continua (CI/CD):**

- Git y GitHub para el control de versiones.
- GitHub Actions para automatizar la compilación, ejecución de pruebas y validaciones.
- Publicación de imágenes en el registro de contenedores.
- Automatización de los procesos de despliegue según las ramas y ambientes definidos.

**7. Capa de monitoreo y seguridad:**

- Prometheus para la recopilación de métricas técnicas.
- Grafana para la visualización de métricas y paneles de monitoreo.
- Trivy para el análisis de vulnerabilidades en imágenes de contenedores.
- Checkov para la validación de configuraciones de infraestructura como código.

### 7.3. Diagrama general de arquitectura

El siguiente diagrama representa la arquitectura objetivo del proyecto y la relación entre sus principales componentes. Su implementación será progresiva y se documentará conforme se realicen las pruebas y despliegues.

```mermaid
flowchart TB
    U["Usuario"]
    W["Navegador web"]
    FE["Frontend<br/>HTML + CSS + Bootstrap + JS"]
    API["Backend<br/>ASP.NET Core Web API"]
    MOD["Módulos funcionales<br/>Help Desk · Activos · Reportes"]
    DB[("PostgreSQL")]
    
    U --> W
    W --> FE
    FE --> API
    API --> MOD
    MOD --> DB

    subgraph DEVOPS["Plataforma DevOps"]
        GIT["GitHub"]
        CI["GitHub Actions<br/>Build · Tests · Validaciones"]
        TR["Trivy + Checkov"]
        ACR["Azure Container Registry"]
        TF["Terraform"]
        AKS["Kubernetes / AKS"]
        MON["Prometheus + Grafana"]
        
        GIT --> CI
        CI --> TR
        TR --> ACR
        ACR --> AKS
        TF --> AKS
        AKS --> MON
    end

    API -. "Despliegue como contenedor" .-> AKS
```

### 7.4. Flujo de trabajo DevOps

El proceso de trabajo previsto será el siguiente:

1. Desarrollo y modificación del código fuente de la aplicación.
2. Registro de los cambios mediante Git y publicación en GitHub.
3. Activación de los workflows de GitHub Actions según los eventos y ramas configurados.
4. Compilación de la aplicación y ejecución de pruebas automatizadas.
5. Análisis de seguridad mediante Trivy y Checkov, según corresponda.
6. Construcción y publicación de imágenes de contenedores en Azure Container Registry.
7. Despliegue de la aplicación en Kubernetes mediante los procesos automatizados definidos.
8. Supervisión de la plataforma mediante Prometheus y Grafana.

### 7.5. Ambientes de trabajo

Se contempla la organización de tres ambientes independientes:

- **Desarrollo (DEV):** destinado a la programación, integración y pruebas iniciales.
- **Pruebas (TEST):** destinado a validar funcionalidades, integración y comportamiento antes de una publicación.
- **Producción (PROD):** destinado a alojar la versión estable de la aplicación.

Cada ambiente tendrá configuraciones y parámetros independientes. Su implementación se realizará progresivamente, priorizando inicialmente el entorno local y evaluando posteriormente el despliegue en Azure de acuerdo con los recursos disponibles y los costos.

### 7.6. Consideraciones de implementación

La arquitectura descrita representa el diseño objetivo de la solución. Los componentes se incorporarán de manera progresiva, comenzando por la aplicación y su base de datos en el entorno local.

La utilización de servicios de Azure, Kubernetes administrado y los procesos completos de CI/CD dependerá de la viabilidad técnica, los créditos disponibles y la evaluación de costos.

Las funcionalidades y componentes se considerarán implementados únicamente cuando hayan sido desarrollados, configurados y verificados mediante pruebas o evidencias correspondientes.


## 8. Plan de trabajo y cronograma

### 8.1. Metodología de trabajo

El proyecto se desarrollará mediante un enfoque incremental, organizando las actividades en fases que permitan construir, integrar y validar progresivamente los componentes de la solución.

Se utilizará Jira para gestionar el backlog, registrar las actividades, establecer prioridades y realizar seguimiento al avance. Git y GitHub permitirán mantener el control de versiones del código fuente, las configuraciones y la documentación.

El desarrollo se realizará de manera individual, asumiendo las responsabilidades de planificación, desarrollo de software, administración de infraestructura, automatización, pruebas y documentación.

### 8.2. Fases del proyecto

**Fase 1. Planificación y diseño**

- Definición del problema, objetivos y alcance.
- Identificación de los requisitos funcionales y técnicos.
- Diseño de la arquitectura general.
- Elaboración del plan de trabajo.
- Creación y organización del backlog en Jira.

**Fase 2. Preparación del entorno de desarrollo**

- Configuración del entorno local de trabajo.
- Instalación y configuración de las herramientas de desarrollo.
- Preparación del repositorio Git y GitHub.
- Instalación y configuración del SDK de .NET.
- Preparación de PostgreSQL y las herramientas necesarias para el desarrollo.

**Fase 3. Desarrollo de la aplicación**

- Creación de la solución ASP.NET Core Web API.
- Diseño de la estructura modular del backend.
- Configuración de PostgreSQL y Entity Framework Core.
- Implementación del módulo de Help Desk y Mesa de Ayuda.
- Implementación del módulo de Gestión de Activos Tecnológicos.
- Desarrollo de reportes e indicadores de gestión.
- Implementación de la interfaz web.
- Ejecución de pruebas funcionales y de integración.

**Fase 4. Contenerización de la aplicación**

- Elaboración de los archivos Dockerfile.
- Configuración de Docker Compose.
- Contenerización del backend y la base de datos.
- Validación del funcionamiento de los componentes mediante contenedores.

**Fase 5. Implementación de infraestructura como código**

- Organización de la estructura de Terraform.
- Creación de módulos reutilizables y parametrizados.
- Definición de los ambientes de desarrollo, pruebas y producción.
- Configuración de los recursos de Azure contemplados en el proyecto.
- Validación de los archivos de infraestructura y revisión de costos.

**Fase 6. Implementación de CI/CD**

- Configuración de los workflows de GitHub Actions.
- Automatización de la compilación del proyecto.
- Integración de pruebas automatizadas.
- Incorporación de validaciones de calidad y seguridad.
- Configuración de publicación de imágenes en Azure Container Registry.
- Preparación de los procesos de despliegue automatizado.

**Fase 7. Orquestación y despliegue**

- Preparación de los manifiestos de Kubernetes.
- Configuración de los recursos necesarios para ejecutar la aplicación.
- Integración con Azure Kubernetes Service, según la viabilidad técnica y económica.
- Despliegue progresivo de los componentes.
- Validación del funcionamiento de la aplicación y su conexión con la base de datos.

**Fase 8. Monitoreo y seguridad**

- Configuración de Prometheus.
- Implementación de paneles de monitoreo en Grafana.
- Supervisión de CPU, memoria, disponibilidad y estado de los componentes.
- Incorporación de análisis de vulnerabilidades con Trivy.
- Validación de infraestructura como código mediante Checkov.

**Fase 9. Pruebas, documentación y cierre**

- Ejecución de pruebas funcionales, técnicas y de integración.
- Validación de los procesos de automatización y despliegue.
- Recopilación de evidencias de implementación.
- Documentación de resultados, dificultades y soluciones.
- Elaboración del informe final.
- Preparación de la demostración del proyecto.

### 8.3. Cronograma estimado

El desarrollo se organizará mediante un cronograma referencial de doce semanas, considerando la ejecución progresiva de las fases y las dependencias entre actividades.

| Semana | Actividades principales |
|---|---|
| 1 | Planificación, requisitos, arquitectura y backlog. |
| 2 | Preparación del entorno y repositorio. |
| 3 | Estructura del backend y configuración de PostgreSQL. |
| 4 | Desarrollo del módulo Help Desk. |
| 5 | Desarrollo del módulo de Gestión de Activos. |
| 6 | Reportes, interfaz web y pruebas funcionales. |
| 7 | Docker y Docker Compose. |
| 8 | Terraform e infraestructura como código. |
| 9 | GitHub Actions y automatización CI/CD. |
| 10 | Kubernetes y preparación del despliegue en Azure. |
| 11 | Prometheus, Grafana y herramientas de seguridad. |
| 12 | Pruebas integrales, evidencias y documentación final. |

### 8.4. Seguimiento y control del proyecto

El seguimiento se realizará mediante Jira, utilizando actividades organizadas por fases y prioridades. Cada tarea contará con una descripción, estado y criterios de aceptación que permitan verificar su cumplimiento.

Los estados de trabajo contemplados serán:

- Pendiente.
- En progreso.
- En revisión.
- Completado.

El repositorio GitHub conservará el historial de cambios y permitirá relacionar las actividades realizadas con sus respectivos entregables.

El avance del proyecto se registrará de acuerdo con las actividades efectivamente ejecutadas y verificadas, diferenciando las tareas planificadas de aquellas que hayan sido implementadas y probadas.


## 9. Requisitos funcionales y no funcionales

### 9.1. Requisitos funcionales

Los requisitos funcionales describen las operaciones y funcionalidades que deberá proporcionar la plataforma para gestionar los servicios de TI y los activos tecnológicos.

**RF-01. Gestión de usuarios:**
- Registrar, consultar, modificar y desactivar usuarios.
- Administrar los datos básicos de los usuarios y su información de contacto.
- Gestionar roles y permisos de acceso a la plataforma.

**RF-02. Gestión de técnicos:**
- Registrar y administrar los técnicos responsables de atender las solicitudes.
- Consultar las solicitudes asignadas a cada técnico.
- Mantener un historial de las actividades realizadas por cada responsable.

**RF-03. Gestión de incidencias y solicitudes:**
- Registrar incidencias y solicitudes de soporte.
- Clasificar las solicitudes por categoría y prioridad.
- Asignar solicitudes a los técnicos responsables.
- Consultar el estado y los detalles de cada solicitud.
- Registrar comentarios y actividades relacionadas con la atención.
- Mantener un historial de cambios y seguimiento.

**RF-04. Gestión del ciclo de atención:**
- Administrar los estados de las solicitudes: abierto, asignado, en proceso, resuelto y cerrado.
- Registrar las fechas de creación, asignación, atención y resolución.
- Identificar solicitudes pendientes y vencidas.
- Consultar los tiempos de atención y resolución.

**RF-05. Gestión de activos tecnológicos:**
- Registrar equipos informáticos y otros activos tecnológicos.
- Almacenar código de inventario, número de serie, marca, modelo y características.
- Asociar activos con usuarios, áreas y ubicaciones.
- Administrar los estados de los activos: disponible, asignado, mantenimiento y baja.
- Consultar el historial de asignaciones y modificaciones.

**RF-06. Gestión de mantenimiento:**
- Registrar mantenimientos preventivos y correctivos.
- Consultar mantenimientos pendientes y realizados.
- Registrar fechas, responsables, observaciones y resultados.
- Mantener un historial de mantenimiento por activo.

**RF-07. Relación entre incidencias y activos:**
- Asociar incidencias y solicitudes con los activos tecnológicos afectados.
- Consultar el historial de incidencias relacionadas con cada activo.
- Facilitar la identificación de equipos con problemas recurrentes.

**RF-08. Reportes e indicadores:**
- Consultar el total de incidencias y solicitudes registradas.
- Visualizar solicitudes por estado, prioridad, categoría y técnico.
- Calcular tiempos promedio de resolución.
- Consultar el porcentaje de solicitudes resueltas.
- Visualizar activos por estado.
- Identificar mantenimientos pendientes y problemas recurrentes.

**RF-09. Seguridad y control de acceso:**
- Permitir el inicio y cierre de sesión.
- Restringir las funcionalidades según los roles y permisos establecidos.
- Proteger las operaciones que modifiquen información del sistema.

**RF-10. Auditoría e historial:**
- Registrar las principales operaciones realizadas en la plataforma.
- Mantener información sobre los cambios efectuados en solicitudes y activos.
- Permitir consultar el historial de actividades para facilitar la trazabilidad.

### 9.2. Requisitos no funcionales

Los requisitos no funcionales establecen las condiciones de calidad, seguridad, rendimiento y operación que deberá cumplir la plataforma.

**RNF-01. Seguridad:**
- Proteger las credenciales y datos de acceso.
- Utilizar mecanismos de autenticación y autorización.
- Administrar la configuración sensible mediante variables de entorno y mecanismos seguros de almacenamiento.
- Aplicar validaciones para reducir riesgos asociados a entradas no confiables.

**RNF-02. Rendimiento:**
- Optimizar las consultas y operaciones sobre la base de datos.
- Evitar operaciones innecesarias que afecten el tiempo de respuesta.
- Permitir la medición del comportamiento de la aplicación mediante pruebas y herramientas de monitoreo.

**RNF-03. Disponibilidad y confiabilidad:**
- Incorporar mecanismos para comprobar la disponibilidad de los componentes.
- Gestionar adecuadamente los errores de aplicación y conexión con la base de datos.
- Permitir identificar fallos mediante registros y métricas.

**RNF-04. Escalabilidad:**
- Mantener una arquitectura que permita ampliar los recursos de ejecución.
- Facilitar la ejecución de la aplicación mediante contenedores.
- Permitir su futura orquestación mediante Kubernetes.

**RNF-05. Mantenibilidad:**
- Organizar el código mediante módulos y responsabilidades claramente definidas.
- Aplicar buenas prácticas de programación.
- Mantener documentación técnica y funcional actualizada.
- Utilizar control de versiones para registrar los cambios.

**RNF-06. Portabilidad:**
- Permitir la ejecución de la aplicación en entornos compatibles con Docker.
- Mantener configuraciones independientes del código fuente.
- Facilitar la reproducción del entorno de desarrollo y pruebas.

**RNF-07. Automatización:**
- Automatizar la compilación y ejecución de pruebas mediante GitHub Actions.
- Incorporar validaciones de calidad y seguridad en los workflows.
- Gestionar la infraestructura mediante Terraform.

**RNF-08. Monitoreo y observabilidad:**
- Recopilar métricas técnicas de los componentes de la plataforma.
- Visualizar indicadores de infraestructura mediante Grafana.
- Supervisar el consumo de CPU, memoria, disponibilidad y estado de los contenedores.

**RNF-09. Gestión de datos:**
- Utilizar PostgreSQL como motor de base de datos.
- Mantener integridad y consistencia en la información almacenada.
- Implementar mecanismos de respaldo y recuperación acordes con el alcance del proyecto.

**RNF-10. Calidad y pruebas:**
- Incorporar pruebas automatizadas para validar los componentes principales.
- Verificar la integración entre backend y base de datos.
- Documentar los resultados de las pruebas y las incidencias identificadas.

### 9.3. Priorización de requisitos

Los requisitos se implementarán de manera progresiva, considerando su importancia para el funcionamiento de la plataforma y las dependencias técnicas entre componentes.

- **Prioridad alta:** autenticación, gestión de usuarios, incidencias, técnicos, activos y persistencia de datos.
- **Prioridad media:** mantenimiento, historial, relación entre incidencias y activos, reportes e indicadores.
- **Prioridad técnica:** contenerización, infraestructura como código, automatización CI/CD, orquestación, monitoreo y seguridad.

La priorización podrá ajustarse durante el desarrollo sin modificar los objetivos generales del proyecto.

### 9.4. Criterios de validación

Cada requisito deberá contar con actividades de implementación y pruebas que permitan comprobar su cumplimiento.

La validación funcional se realizará mediante pruebas de las operaciones disponibles en la plataforma. Los requisitos técnicos se comprobarán mediante pruebas de integración, ejecución de workflows, validaciones de infraestructura y herramientas de monitoreo.

Los requisitos se considerarán cumplidos únicamente cuando exista evidencia verificable de su implementación y funcionamiento.

