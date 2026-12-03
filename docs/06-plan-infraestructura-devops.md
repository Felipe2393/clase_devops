# Plan de Infraestructura y DevOps – Plataforma ITSM & Asset Management

## 1. Introducción

El presente documento establece el plan de infraestructura y prácticas DevOps para la Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

Se describen los componentes de infraestructura, aprovisionamiento mediante Terraform, contenerización, orquestación, integración y entrega continua, monitoreo y controles de seguridad.

La estrategia contempla una implementación progresiva, iniciando con un entorno local y avanzando hacia los ambientes de nube cuando las condiciones técnicas y económicas lo permitan.

## 2. Objetivos

- Diseñar una infraestructura reproducible mediante Infrastructure as Code.
- Definir ambientes Development, Testing y Production.
- Contenerizar la aplicación y sus dependencias.
- Automatizar compilación, pruebas y despliegues mediante GitHub Actions.
- Preparar la solución para su ejecución en Kubernetes.
- Incorporar monitoreo técnico con Prometheus y Grafana.
- Integrar controles de seguridad y calidad.
- Administrar configuraciones y secretos de forma segura.
- Controlar los costos asociados a los recursos de Microsoft Azure.

## 3. Estrategia de implementación

La implementación se desarrollará por etapas para reducir riesgos y facilitar la validación de cada componente.

### 3.1. Etapa local

Se utilizará el entorno local para desarrollar y validar la aplicación y los componentes DevOps.

Herramientas:

- Ubuntu sobre WSL2.
- Visual Studio Code.
- .NET 10 SDK.
- Docker Desktop.
- Docker Compose.
- PostgreSQL.
- Git.
- Terraform CLI.
- Kubernetes local, mediante una herramienta compatible, cuando corresponda.

Objetivos:

- Desarrollar la aplicación.
- Validar la conexión con PostgreSQL.
- Construir imágenes Docker.
- Ejecutar pruebas automatizadas.
- Validar manifiestos Kubernetes.
- Preparar módulos Terraform.
- Probar los workflows de integración continua.

### 3.2. Etapa de nube

Se evaluará el aprovisionamiento de infraestructura en Microsoft Azure.

Servicios previstos:

- Azure Resource Group.
- Azure Virtual Network.
- Azure Container Registry.
- Azure Kubernetes Service.
- Azure Storage Account.
- Componentes de identidad y acceso.
- Recursos de monitoreo, cuando sean necesarios.

La creación de recursos estará condicionada a la disponibilidad de créditos, elegibilidad de servicios y evaluación previa de costos.

## 4. Arquitectura de infraestructura

La arquitectura prevista contempla la ejecución de la aplicación contenerizada sobre una plataforma Kubernetes.

### 4.1. Componentes

| Componente | Servicio o herramienta | Función |
|---|---|---|
| Infraestructura como código | Terraform | Crear y administrar recursos. |
| Contenedores | Docker | Empaquetar la aplicación. |
| Registro de imágenes | Azure Container Registry | Almacenar imágenes. |
| Orquestación | Azure Kubernetes Service | Ejecutar y administrar contenedores. |
| Red | Azure Virtual Network | Organizar la conectividad. |
| Almacenamiento | Azure Storage Account | Almacenar archivos y recursos necesarios. |
| Base de datos | PostgreSQL | Persistencia de información. |
| CI/CD | GitHub Actions | Automatizar compilación y despliegue. |
| Monitoreo | Prometheus y Grafana | Supervisar la infraestructura. |

La modalidad de alojamiento de PostgreSQL, la conectividad y los componentes adicionales se definirán durante el diseño detallado y la evaluación de costos.

### 4.2. Diagrama general de infraestructura

```mermaid id="3c1z0w"
flowchart TD
    DEV[Desarrollador] --> GIT[GitHub Repository]
    GIT --> CI[GitHub Actions]
    CI --> TEST[Build y pruebas]
    TEST --> SEC[Análisis de seguridad]
    SEC --> ACR[Azure Container Registry]
    ACR --> AKS[Azure Kubernetes Service]
    AKS --> APP[Aplicación ITSM]
    APP --> DB[(PostgreSQL)]
    AKS --> MON[Prometheus]
    MON --> GRAF[Grafana]
    TF[Terraform] --> AZ[Infraestructura Azure]
    AZ --> ACR
    AZ --> AKS
```

## 5. Infraestructura como código con Terraform

Terraform será utilizado para definir, aprovisionar y administrar la infraestructura.

El objetivo es evitar la creación manual de recursos y mantener la infraestructura versionada y reproducible.

### 5.1. Recursos previstos

- Resource Group.
- Virtual Network.
- Subnets.
- Azure Container Registry.
- Azure Kubernetes Service.
- Storage Account.
- Configuración de identidad y permisos.
- Recursos complementarios necesarios para la arquitectura.

### 5.2. Organización de Terraform

La infraestructura se organizará mediante módulos reutilizables.

Estructura prevista:

```text
infra/
├── modules/
│   ├── resource-group/
│   ├── networking/
│   ├── container-registry/
│   ├── kubernetes/
│   └── storage/
│
├── environments/
│   ├── dev/
│   ├── test/
│   └── prod/
│
├── providers.tf
├── versions.tf
└── README.md
```

### 5.3. Modularidad y parametrización

Los módulos permitirán reutilizar configuraciones y separar las responsabilidades de cada recurso.

Se utilizarán variables para definir:

- Ubicación de Azure.
- Nombre del entorno.
- Identificadores de recursos.
- Configuración de red.
- Tamaños y capacidades.
- Parámetros de Kubernetes.
- Configuración de almacenamiento.

No se incluirán credenciales ni secretos directamente en los archivos Terraform.

### 5.4. Ambientes

Se definirán tres ambientes lógicos:

| Ambiente | Propósito |
|---|---|
| Development | Desarrollo y validación inicial. |
| Testing | Pruebas funcionales, integración y calidad. |
| Production | Despliegue final de la solución. |

Cada ambiente tendrá configuración independiente y parámetros específicos.

La separación podrá implementarse mediante configuraciones y estados independientes de Terraform.

### 5.5. Estado de Terraform

El estado de Terraform se administrará de manera controlada.

Se evaluará el uso de Azure Storage como backend remoto para los ambientes de nube.

Para las pruebas locales iniciales podrá utilizarse el estado local.

Se deberán considerar:

- Protección del archivo de estado.
- Separación de estados por ambiente.
- Control de acceso.
- Bloqueo del estado cuando el backend lo permita.
- Respaldo y recuperación.

Los archivos de estado no deberán incorporarse al repositorio Git.

## 6. Contenerización con Docker

Docker permitirá empaquetar la aplicación y sus dependencias en imágenes reproducibles.

### 6.1. Componentes contenerizados

- Backend ASP.NET Core Web API.
- Frontend web, según la estrategia de publicación.
- PostgreSQL para el entorno local.
- Componentes adicionales necesarios para pruebas.

### 6.2. Dockerfile

Se implementará un Dockerfile con construcción multi-stage.

La estrategia permitirá:

- Separar compilación y ejecución.
- Reducir dependencias de la imagen final.
- Mantener versiones controladas de la plataforma .NET.
- Facilitar la construcción automatizada.
- Evitar incorporar secretos en las imágenes.

### 6.3. Docker Compose

Docker Compose permitirá levantar el entorno local de manera coordinada.

Servicios previstos:

- API.
- PostgreSQL.
- Frontend, si se publica como servicio independiente.

Se configurarán redes, volúmenes y variables de entorno según las necesidades de cada servicio.

## 7. Orquestación con Kubernetes

Kubernetes será utilizado para definir y administrar la ejecución de los contenedores.

Azure Kubernetes Service será la plataforma objetivo para el despliegue en nube.

### 7.1. Recursos Kubernetes

Se prevé utilizar:

- Deployment.
- Service.
- ConfigMap.
- Secret.
- Ingress, cuando corresponda.
- Namespace.
- PersistentVolume y PersistentVolumeClaim cuando sean necesarios.

### 7.2. Organización por ambientes

Se utilizarán namespaces o configuraciones separadas para organizar los ambientes.

La estrategia deberá permitir desplegar versiones independientes y controlar los recursos utilizados.

### 7.3. Salud de la aplicación

Se configurarán mecanismos de comprobación de estado:

- Liveness Probe.
- Readiness Probe.
- Startup Probe, cuando corresponda.

Estas comprobaciones permitirán detectar contenedores que requieran reinicio y evitar enviar tráfico a instancias que todavía no estén listas.

### 7.4. Recursos y escalabilidad

Se definirán solicitudes y límites de CPU y memoria para los contenedores.

Se evaluará la configuración de réplicas y escalabilidad según las necesidades de la aplicación y la capacidad disponible.

## 8. Integración y entrega continua con GitHub Actions

GitHub Actions permitirá automatizar los procesos de integración y despliegue.

### 8.1. Integración continua (CI)

La integración continua se ejecutará ante cambios en el repositorio.

Actividades previstas:

1. Obtener el código fuente.
2. Configurar el entorno .NET.
3. Restaurar dependencias.
4. Compilar la solución.
5. Ejecutar pruebas automatizadas.
6. Analizar la calidad y seguridad.
7. Construir la imagen Docker.
8. Publicar artefactos o imágenes cuando corresponda.

### 8.2. Entrega y despliegue continuo (CD)

El proceso de entrega permitirá publicar versiones validadas de la aplicación.

Actividades previstas:

1. Validar la compilación y las pruebas.
2. Construir la imagen Docker.
3. Etiquetar la imagen con una versión identificable.
4. Publicar la imagen en Azure Container Registry.
5. Actualizar los manifiestos o parámetros de despliegue.
6. Desplegar en el ambiente autorizado.
7. Verificar el estado de la aplicación.

### 8.3. Estrategia de ramas

Se utilizará una estrategia basada en ramas:

| Rama | Propósito |
|---|---|
| main | Código estable y versiones aprobadas. |
| develop | Integración de funcionalidades. |
| feature/* | Desarrollo de funcionalidades. |
| hotfix/* | Correcciones urgentes. |

Los disparadores y condiciones de despliegue se definirán para impedir que cambios no validados lleguen a producción.

### 8.4. Despliegues por ambiente

| Ambiente | Disparador previsto | Validación |
|---|---|---|
| Development | Cambios integrados en develop | Compilación y pruebas. |
| Testing | Cambios promovidos a la rama o versión de pruebas | Pruebas de integración y validación. |
| Production | Versión aprobada desde main | Aprobación y verificación del despliegue. |

Los despliegues a ambientes superiores requerirán controles adicionales y gestión segura de credenciales.

## 9. Monitoreo y observabilidad

Prometheus y Grafana permitirán supervisar la salud técnica de la plataforma.

### 9.1. Prometheus

Será responsable de recopilar y almacenar métricas.

Métricas previstas:

- Uso de CPU.
- Uso de memoria.
- Estado de pods.
- Reinicios de contenedores.
- Disponibilidad de servicios.
- Uso de recursos de Kubernetes.

### 9.2. Grafana

Permitirá visualizar las métricas mediante paneles.

Paneles previstos:

- Estado general del clúster.
- Uso de CPU.
- Uso de memoria.
- Estado y disponibilidad de pods.
- Reinicios de contenedores.
- Recursos utilizados por los servicios.

### 9.3. Logs

Se contemplará la recopilación de logs de aplicación y contenedores.

Los registros deberán permitir identificar errores y facilitar el diagnóstico de problemas.

La solución de almacenamiento y consulta de logs se definirá de acuerdo con las herramientas disponibles y el alcance final de implementación.

### 9.4. Diferenciación de indicadores

Se mantendrán dos enfoques de monitoreo:

**Indicadores funcionales de la aplicación:**

- Incidencias registradas.
- Incidencias resueltas.
- Tiempo promedio de resolución.
- Activos por estado.
- Mantenimientos pendientes.

**Indicadores técnicos de infraestructura:**

- CPU.
- Memoria.
- Disponibilidad.
- Estado de pods.
- Reinicios de contenedores.
- Uso de recursos.

Los indicadores funcionales se consultarán desde la plataforma ITSM y los indicadores técnicos mediante Prometheus y Grafana.

## 10. Seguridad y calidad DevSecOps

Se incorporarán herramientas de análisis para identificar vulnerabilidades y configuraciones inseguras.

### 10.1. Trivy

Se utilizará Trivy para analizar:

- Imágenes Docker.
- Vulnerabilidades de dependencias y paquetes.
- Configuraciones de contenedores cuando corresponda.
- Archivos de infraestructura compatibles.

### 10.2. Checkov

Se utilizará Checkov para analizar archivos Terraform y detectar configuraciones que no cumplan buenas prácticas de seguridad.

### 10.3. Controles adicionales

- Validación de código.
- Ejecución de pruebas automatizadas.
- Revisión de dependencias.
- Protección de ramas.
- Gestión de secretos.
- Mínimos privilegios.
- Revisión de permisos de infraestructura.

Los resultados de los análisis deberán conservarse como evidencia del pipeline.

## 11. Gestión de secretos y accesos

La solución utilizará mecanismos seguros para administrar credenciales y configuraciones sensibles.

Se considerarán:

- GitHub Secrets para credenciales y parámetros sensibles utilizados por los workflows.
- Azure Key Vault cuando su incorporación sea viable.
- Kubernetes Secrets para configuraciones sensibles durante la ejecución.
- Variables de entorno para parámetros de aplicación.
- Identidades administradas y autenticación OIDC cuando sea viable.

No se incluirán contraseñas, tokens ni claves privadas en el repositorio.

Se priorizará el uso de identidades y permisos mínimos necesarios.

## 12. Control de costos en Microsoft Azure

El proyecto contempla el uso de una suscripción de evaluación de Microsoft Azure.

La infraestructura se implementará de manera controlada, considerando el presupuesto y los créditos disponibles.

### 12.1. Principios de control

- Evaluar los costos antes de crear recursos.
- Evitar recursos innecesarios.
- Utilizar configuraciones pequeñas para pruebas cuando sea técnicamente posible.
- Revisar los recursos activos después de cada práctica.
- Detener o eliminar recursos cuando ya no sean necesarios.
- Evitar la conversión de la suscripción a un plan de pago sin una decisión expresa.

### 12.2. Consideraciones

Los servicios de Kubernetes, máquinas virtuales, discos, redes y almacenamiento pueden generar costos.

La disponibilidad de créditos no garantiza que todos los servicios estén cubiertos ni elimina el riesgo de cargos si cambia el tipo de suscripción.

Las alertas presupuestarias permiten supervisar el gasto, pero no deben considerarse un límite automático de consumo.

### 12.3. Estrategia de implementación económica

Se priorizará la validación local mediante Docker Compose y Kubernetes local.

La creación de recursos en Azure se realizará únicamente cuando exista una justificación técnica y una evaluación de costos aceptable.

La infraestructura de producción se mantendrá como objetivo de diseño y se desplegará solamente si las condiciones económicas y técnicas lo permiten.

## 13. Evidencias de implementación

Se recopilarán evidencias durante las distintas etapas del proyecto.

| Componente | Evidencia prevista |
|---|---|
| Terraform | Código, módulos, variables y resultados de validación. |
| Docker | Dockerfile, construcción y ejecución de imágenes. |
| Docker Compose | Servicios levantados y comunicación entre contenedores. |
| Kubernetes | Manifiestos y estado de recursos desplegados. |
| GitHub Actions | Ejecuciones de workflows y resultados. |
| ACR | Imágenes publicadas, si se implementa en Azure. |
| AKS | Recursos y aplicación desplegada, si se implementa en Azure. |
| Prometheus | Métricas recopiladas. |
| Grafana | Paneles de monitoreo. |
| Trivy | Resultados del análisis de imágenes. |
| Checkov | Resultados del análisis Terraform. |

Las evidencias distinguirán claramente entre diseño, configuración, ejecución local y despliegue en nube.

## 14. Criterios de aceptación técnica

Se considerará que la implementación cumple los objetivos técnicos cuando se verifiquen los siguientes criterios:

- Infraestructura definida mediante Terraform.
- Módulos reutilizables y parametrizados.
- Configuración diferenciada por ambiente.
- Aplicación contenerizada.
- Ejecución coordinada mediante Docker Compose.
- Compilación y pruebas automatizadas.
- Pipeline CI/CD configurado.
- Estrategia de despliegue por ambiente documentada.
- Monitoreo técnico con Prometheus y Grafana.
- Análisis de seguridad mediante Trivy y Checkov.
- Configuración segura de variables y secretos.
- Evidencias verificables de los componentes implementados.

El cumplimiento de cada criterio dependerá de su implementación y validación efectiva.

## 15. Consideraciones finales

El plan de infraestructura y DevOps establece las prácticas necesarias para automatizar el ciclo de vida de la plataforma.

Terraform permitirá administrar infraestructura como código; Docker y Kubernetes facilitarán la ejecución de la aplicación; GitHub Actions automatizará los procesos de integración y despliegue; Prometheus y Grafana permitirán supervisar la salud técnica; y Trivy y Checkov incorporarán controles de seguridad.

La implementación se desarrollará progresivamente, priorizando las validaciones locales y controlando cuidadosamente los costos antes de utilizar recursos de Microsoft Azure.
