# Plan de Evidencias y Entregables – Plataforma ITSM & Asset Management DevOps

## 1. Introducción

El presente documento establece la estrategia de recopilación, organización y presentación de evidencias del proyecto Plataforma de Gestión de Servicios TI y Activos Tecnológicos con Implementación DevOps en Microsoft Azure.

Las evidencias permitirán demostrar el desarrollo de la aplicación, la implementación de la infraestructura, la automatización de procesos CI/CD, la ejecución de pruebas y la supervisión de los componentes tecnológicos.

Se mantendrá una relación entre los requisitos del proyecto, las actividades realizadas y los resultados verificables.

## 2. Objetivos

- Organizar las evidencias generadas durante el desarrollo.
- Demostrar el cumplimiento de los entregables establecidos.
- Mantener trazabilidad entre requisitos, implementación y pruebas.
- Registrar resultados reales de ejecución.
- Facilitar la elaboración del informe final.
- Proporcionar material verificable para una demostración técnica.
- Diferenciar los componentes planificados, implementados, probados y desplegados.

## 3. Estructura de almacenamiento de evidencias

Las evidencias se organizarán dentro del repositorio del proyecto mediante una estructura independiente de la documentación técnica.

Estructura propuesta:

```text
devops-proyecto/
│
├── docs/
│   ├── 01-definicion-proyecto.md
│   ├── 02-backlog-proyecto.md
│   ├── 03-diseno-funcional.md
│   ├── 04-diseno-base-datos.md
│   ├── 05-diseno-tecnico.md
│   ├── 06-plan-infraestructura-devops.md
│   ├── 07-plan-pruebas-seguridad.md
│   ├── 08-plan-evidencias-entregables.md
│   └── 09-estructura-informe-final.md
│
├── evidencias/
│   ├── 01-jira-backlog/
│   ├── 02-aplicacion/
│   ├── 03-base-datos/
│   ├── 04-docker/
│   ├── 05-terraform/
│   ├── 06-azure/
│   ├── 07-cicd/
│   ├── 08-kubernetes/
│   ├── 09-monitorizacion/
│   ├── 10-seguridad/
│   └── 11-pruebas/
│
├── src/
├── tests/
├── infrastructure/
├── docker/
├── .github/
└── README.md
```

La estructura definitiva podrá ajustarse conforme se implemente la solución.

## 4. Evidencias del backlog y planificación

Se recopilarán evidencias de la gestión del proyecto mediante Jira.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-01 | Proyecto Jira | Creación del proyecto y configuración inicial. |
| EV-02 | Backlog | Registro de épicas e historias de usuario. |
| EV-03 | Historias de usuario | Descripción y criterios de aceptación. |
| EV-04 | Planificación | Prioridades, responsables y fechas. |
| EV-05 | Seguimiento | Estados y avance de las actividades. |

## 5. Evidencias de desarrollo de la aplicación

Se documentará la implementación funcional de la plataforma.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-06 | Estructura de solución | Organización de proyectos y capas de la aplicación. |
| EV-07 | Autenticación | Funcionamiento del inicio de sesión. |
| EV-08 | Gestión de usuarios | Registro y administración de usuarios. |
| EV-09 | Help Desk | Registro y seguimiento de incidencias. |
| EV-10 | Asignación de incidencias | Asignación de técnicos y actualización de estados. |
| EV-11 | Gestión de activos | Registro y consulta del inventario. |
| EV-12 | Mantenimiento | Registro e historial de mantenimiento. |
| EV-13 | Reportes | Indicadores funcionales de la plataforma. |
| EV-14 | Integración con PostgreSQL | Persistencia y consulta de información. |

## 6. Evidencias de base de datos

Se recopilarán evidencias que demuestren la implementación del modelo de datos.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-15 | Modelo entidad-relación | Diagrama de entidades y relaciones. |
| EV-16 | Esquema PostgreSQL | Estructura de tablas y restricciones. |
| EV-17 | Migraciones EF Core | Creación y actualización del esquema. |
| EV-18 | Integridad de datos | Validación de claves y relaciones. |
| EV-19 | Consultas | Resultados de consultas y operaciones principales. |

## 7. Evidencias de Docker y contenerización

Se documentará el proceso de construcción y ejecución de los contenedores.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-20 | Dockerfile | Configuración de construcción de la imagen. |
| EV-21 | Imagen Docker | Imagen generada para la aplicación. |
| EV-22 | Docker Compose | Configuración de servicios y dependencias. |
| EV-23 | Contenedores activos | Evidencia de ejecución de los servicios. |
| EV-24 | Comunicación | Validación de comunicación entre aplicación y base de datos. |
| EV-25 | Persistencia | Validación de persistencia mediante volúmenes. |

## 8. Evidencias de infraestructura como código

Se recopilarán evidencias de la infraestructura definida mediante Terraform.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-26 | Estructura Terraform | Organización de módulos y archivos. |
| EV-27 | Variables | Parametrización de recursos. |
| EV-28 | Ambientes | Configuración de dev, test y prod. |
| EV-29 | Terraform fmt | Resultado de validación de formato. |
| EV-30 | Terraform validate | Resultado de validación de configuración. |
| EV-31 | Terraform plan | Plan de recursos propuestos. |
| EV-32 | Recursos Azure | Evidencia de recursos realmente creados, si se realiza el despliegue. |

La evidencia de infraestructura deberá distinguir entre configuración escrita, validación local y aprovisionamiento real en Azure.

## 9. Evidencias de Microsoft Azure

Cuando se realice el despliegue en Azure, se recopilarán evidencias de los servicios utilizados.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-33 | Resource Group | Grupo de recursos del proyecto. |
| EV-34 | Azure Container Registry | Registro de imágenes. |
| EV-35 | Azure Kubernetes Service | Clúster Kubernetes. |
| EV-36 | Azure Storage | Servicio de almacenamiento. |
| EV-37 | Virtual Network | Configuración de red. |
| EV-38 | Despliegue | Evidencia de recursos y servicios operativos. |

Las capturas deberán evitar mostrar credenciales, tokens, claves, información personal o datos sensibles.

Si el despliegue en Azure no se realiza, se documentarán únicamente las configuraciones y validaciones que sí se hayan completado.

## 10. Evidencias de CI/CD

Se recopilarán evidencias de los workflows de GitHub Actions.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-39 | Workflow CI | Archivo de configuración de integración continua. |
| EV-40 | Compilación | Resultado del proceso de build. |
| EV-41 | Pruebas automatizadas | Resultado de ejecución de pruebas. |
| EV-42 | Workflow CD | Configuración del proceso de despliegue. |
| EV-43 | Ejecución del pipeline | Historial de ejecuciones en GitHub Actions. |
| EV-44 | Ambientes | Evidencia de los despliegues por ambiente, si se implementan. |
| EV-45 | Gestión de secretos | Configuración segura sin exponer valores sensibles. |

## 11. Evidencias de Kubernetes

Se recopilarán evidencias de la ejecución y administración de los componentes desplegados en Kubernetes.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-46 | Deployments | Configuración de despliegues. |
| EV-47 | Pods | Estado de los contenedores. |
| EV-48 | Services | Exposición y comunicación de servicios. |
| EV-49 | ConfigMaps y Secrets | Configuración y gestión de información sensible. |
| EV-50 | Health checks | Comprobaciones de disponibilidad. |
| EV-51 | Recuperación | Comportamiento ante fallos controlados. |

## 12. Evidencias de monitoreo y observabilidad

Se documentará la supervisión de la infraestructura y los servicios.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-52 | Prometheus | Configuración y recolección de métricas. |
| EV-53 | Grafana | Panel principal de monitoreo. |
| EV-54 | CPU | Consumo de procesador. |
| EV-55 | Memoria | Uso de memoria. |
| EV-56 | Pods | Estado y disponibilidad. |
| EV-57 | Logs | Consulta de registros disponibles. |
| EV-58 | Alertas | Configuración y validación de alertas, si se implementan. |

Los indicadores de monitoreo técnico se diferenciarán de los reportes funcionales de Help Desk y gestión de activos.

## 13. Evidencias de seguridad

Se recopilarán resultados de los controles de seguridad incorporados al proyecto.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-59 | Trivy | Análisis de vulnerabilidades de imágenes y componentes compatibles. |
| EV-60 | Checkov | Análisis de configuraciones Terraform. |
| EV-61 | Autenticación | Validación de acceso de usuarios. |
| EV-62 | Autorización | Validación de permisos por roles. |
| EV-63 | Protección de secretos | Evidencia de manejo seguro de credenciales. |
| EV-64 | Validación de entradas | Pruebas de datos inválidos y entradas no permitidas. |

## 14. Evidencias de pruebas

Los resultados de las pruebas serán registrados para demostrar la calidad de la solución.

| Código | Evidencia | Descripción |
|---|---|---|
| EV-65 | Pruebas unitarias | Resultados de xUnit. |
| EV-66 | Pruebas de integración | Validación de comunicación entre componentes. |
| EV-67 | Pruebas funcionales | Validación de módulos. |
| EV-68 | Pruebas API | Resultados de solicitudes HTTP. |
| EV-69 | Pruebas de base de datos | Validación de persistencia e integridad. |
| EV-70 | Pruebas de contenedores | Validación de ejecución Docker. |
| EV-71 | Pruebas Kubernetes | Validación de recursos y disponibilidad. |
| EV-72 | Registro de defectos | Errores identificados y correcciones realizadas. |

## 15. Convención de nombres

Los archivos de evidencia seguirán una nomenclatura uniforme.

Formato:

```text
EV-XX-descripcion-fecha.ext
```

Ejemplos:

```text
EV-01-proyecto-jira-2026-12-01.png
EV-20-dockerfile-2026-12-01.png
EV-30-terraform-validate-2026-12-01.txt
EV-40-github-actions-build-2026-12-01.png
EV-53-grafana-dashboard-2026-12-01.png
```

Se utilizarán nombres descriptivos y fechas reales de recopilación.

## 16. Control y trazabilidad de evidencias

Cada evidencia deberá contar con información que permita identificar su origen y propósito.

Se utilizará el siguiente registro:

| Campo | Descripción |
|---|---|
| Código | Identificador único de evidencia. |
| Nombre | Nombre del archivo. |
| Componente | Módulo o servicio relacionado. |
| Fecha | Fecha de obtención. |
| Estado | Pendiente, recopilada o validada. |
| Descripción | Resultado que demuestra. |
| Ubicación | Ruta dentro del repositorio. |

Las evidencias deberán estar relacionadas con los requisitos, historias de usuario y pruebas correspondientes.

## 17. Estados de implementación y validación

Para evitar confusiones sobre el avance real del proyecto, se utilizarán los siguientes estados:

| Estado | Significado |
|---|---|
| Planificado | Definido en la documentación, pero aún no implementado. |
| En desarrollo | Se está trabajando en el componente. |
| Implementado | El componente ha sido desarrollado o configurado. |
| Validado localmente | Se ha comprobado su funcionamiento en el entorno local. |
| Desplegado | Se encuentra instalado en el ambiente correspondiente. |
| Verificado | Se cuenta con evidencia que demuestra el resultado esperado. |

Un componente podrá tener diferentes estados según la actividad evaluada. La documentación no deberá presentar como desplegado o verificado aquello que únicamente esté planificado.

## 18. Preparación de la demostración técnica

Se organizarán evidencias para facilitar una demostración del proyecto.

La demostración técnica podrá incluir:

1. Presentación del problema y la solución propuesta.
2. Recorrido por los módulos de la aplicación.
3. Registro y seguimiento de incidencias.
4. Gestión de activos y mantenimientos.
5. Ejecución de contenedores.
6. Validación de infraestructura con Terraform.
7. Ejecución de workflows CI/CD.
8. Visualización de métricas en Grafana.
9. Resultados de pruebas y análisis de seguridad.

La demostración se adaptará a los componentes realmente implementados y al entorno disponible.

## 19. Relación con la rúbrica de evaluación

| Criterio | Evidencias relacionadas |
|---|---|
| Backlog | EV-01 a EV-05. |
| Infraestructura como código | EV-26 a EV-38. |
| CI/CD | EV-39 a EV-45. |
| Monitoreo | EV-52 a EV-58. |
| Aplicación funcional | EV-06 a EV-19. |
| Informe | Documentación y evidencias de todos los componentes. |
| Demostración | Evidencias de aplicación, infraestructura, CI/CD y monitoreo. |
| Seguridad y extras | EV-59 a EV-64. |
| Pruebas | EV-65 a EV-72. |

## 20. Consideraciones finales

El plan de evidencias permitirá mantener un registro organizado y verificable de los avances del proyecto.

La recopilación se realizará de manera progresiva, desde la planificación hasta las pruebas y el despliegue.

Las evidencias serán utilizadas como respaldo del informe final y de la demostración técnica, garantizando que los resultados presentados correspondan a actividades realmente ejecutadas.